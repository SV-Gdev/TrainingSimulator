using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Event-driven grenade. No reference to EnemyHealthManager or EnemyStateMachine.
/// RAISES:  OnEnemyDamageRequested, OnEnemyKnockbackRequested, OnGrenadeExploded
/// LISTENS: OnLevelCleared / OnVictory (removes live grenades when a level ends)
/// </summary>
public class Grenade : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] float timer = 2f;
    float countdown;

    [Header("Explosion Metrics")]
    public float radius = 8f;
    public int maxDamage = 100;

    [Header("Pushback Settings")]
    [Tooltip("The power of the explosion pushback. Try values between 1000 - 2500 for noticeable physics!")]
    public float pushbackForce = 1500f;

    [Tooltip("Applies upward lift sending objects airborne.")]
    public float upwardModifier = 1.5f;

    public ForceMode pushbackMode = ForceMode.Impulse;

    bool hasExploded;
    [HideInInspector] public bool isThrown = false;

    [Header("Visual Effects")]
    [SerializeField] GameObject ExplodingParticle;

    private void OnEnable()
    {
        GameEvents.OnLevelCleared += HandleLevelCleared;
        GameEvents.OnVictory += HandleVictory;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelCleared -= HandleLevelCleared;
        GameEvents.OnVictory -= HandleVictory;
    }

    void Start()
    {
        countdown = timer;
    }

    void Update()
    {
        if (!isThrown || hasExploded) return;

        countdown -= Time.deltaTime;
        if (countdown <= 0)
        {
            Explode();
        }
    }

    public void Throw(float throwForce = 15f)
    {
        transform.SetParent(null);

        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;

            Transform camTransform = Camera.main != null ? Camera.main.transform : transform;
            rb.AddForce(camTransform.forward * throwForce + Vector3.up * 3f, ForceMode.VelocityChange);
        }

        isThrown = true;
    }

    public void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        if (ExplodingParticle != null)
        {
            GameObject spawnedParticle = Instantiate(ExplodingParticle, transform.position, Quaternion.identity);
            Destroy(spawnedParticle, 2f);
        }

        // Camera shake / sound / etc. can listen to this - the grenade doesn't care who does
        GameEvents.GrenadeExploded(transform.position, radius);

        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

        HashSet<Rigidbody> processedRigidbodies = new HashSet<Rigidbody>();
        HashSet<GameObject> processedTargets = new HashSet<GameObject>();

        foreach (Collider nearbyObject in colliders)
        {
            float distance = Vector3.Distance(transform.position, nearbyObject.transform.position);
            float falloffFactor = Mathf.Clamp01(1f - (distance / radius));
            float finalPushForce = pushbackForce * falloffFactor;

            // --- Physics pushback for any rigidbody ---
            Rigidbody rb = nearbyObject.GetComponentInParent<Rigidbody>();

            if (rb != null && !processedRigidbodies.Contains(rb))
            {
                processedRigidbodies.Add(rb);

                if (rb.isKinematic) rb.isKinematic = false;

                rb.AddExplosionForce(finalPushForce, transform.position, radius, upwardModifier, pushbackMode);
            }

            // --- Damage + knockback requests ---
            // Dedupe per body so an enemy with several colliders only takes ONE hit.
            GameObject target = rb != null ? rb.gameObject : nearbyObject.gameObject;
            if (processedTargets.Contains(target)) continue;
            processedTargets.Add(target);

            int finalDamage = Mathf.RoundToInt(maxDamage * falloffFactor);

            // EnemyHealthManager ignores anything that isn't a registered enemy,
            // and alerts the enemy's state machine itself if it survives.
            GameEvents.EnemyDamageRequested(target, finalDamage);
            GameEvents.EnemyKnockbackRequested(transform.position, finalPushForce, radius, upwardModifier, target);
        }

        Destroy(gameObject);
    }

    private void HandleLevelCleared(int level) => Destroy(gameObject);
    private void HandleVictory() => Destroy(gameObject);

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}