using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class EnemyHealthManager : MonoBehaviour
{
    [Serializable]
    public class EnemyTargetData
    {
        public GameObject enemyGameObject;
        public bool isArmor = false;

        [Header("Stats")]
        public float maxHealth = 100f;
        public float maxArmor = 50f;
        public int scoreValue = 10;

        [Header("Live Runtime Stats")]
        public float currentHealth;
        public float currentArmor;

        [HideInInspector] public bool isDead;
        [HideInInspector] public NavMeshAgent agent;
        [HideInInspector] public Rigidbody rb;
        [HideInInspector] public EnemyStateMachine stateMachine;
        [HideInInspector] public Coroutine knockbackRoutine;
    }

    [Header("Pre-placed Enemies (optional - runtime enemies self-register via EnemyRegistrar)")]
    [SerializeField] private List<EnemyTargetData> enemyList = new List<EnemyTargetData>();

    private readonly Dictionary<GameObject, EnemyTargetData> enemyLookup = new Dictionary<GameObject, EnemyTargetData>();

    private void OnEnable()
    {
        GameEvents.OnEnemyRegisterRequested += HandleRegister;
        GameEvents.OnEnemyUnregisterRequested += HandleUnregister;
        GameEvents.OnEnemyDamageRequested += HandleDamage;
        GameEvents.OnEnemyKnockbackRequested += HandleKnockback;
    }

    private void OnDisable()
    {
        GameEvents.OnEnemyRegisterRequested -= HandleRegister;
        GameEvents.OnEnemyUnregisterRequested -= HandleUnregister;
        GameEvents.OnEnemyDamageRequested -= HandleDamage;
        GameEvents.OnEnemyKnockbackRequested -= HandleKnockback;
    }

    private void Start()
    {
        foreach (var e in enemyList.ToArray())
            Init(e);
    }

    private void HandleRegister(EnemyRegistration r)
    {
        if (r == null || r.enemy == null) return;

        if (enemyLookup.TryGetValue(r.enemy, out var existing))
        {
            existing.isArmor = r.isArmor;
            existing.maxHealth = r.maxHealth;
            existing.maxArmor = r.maxArmor;
            existing.scoreValue = r.scoreValue;
            Init(existing);
            return;
        }

        var data = new EnemyTargetData
        {
            enemyGameObject = r.enemy,
            isArmor = r.isArmor,
            maxHealth = r.maxHealth,
            maxArmor = r.maxArmor,
            scoreValue = r.scoreValue
        };
        enemyList.Add(data);  
        Init(data);
    }

    private void HandleUnregister(GameObject go)
    {
        if (go == null || !enemyLookup.TryGetValue(go, out var data)) return;

        if (data.knockbackRoutine != null) StopCoroutine(data.knockbackRoutine);
        enemyLookup.Remove(go);
        enemyList.Remove(data);
    }

    private void Init(EnemyTargetData e)
    {
        if (e.enemyGameObject == null) return;

        e.currentHealth = e.maxHealth;
        e.currentArmor = e.isArmor ? Mathf.Max(0f, e.maxArmor) : 0f;
        e.isDead = false;

        e.agent = e.enemyGameObject.GetComponent<NavMeshAgent>();
        e.rb = e.enemyGameObject.GetComponent<Rigidbody>();
        e.stateMachine = e.enemyGameObject.GetComponent<EnemyStateMachine>();

        enemyLookup[e.enemyGameObject] = e;
    }

    private void HandleDamage(GameObject hitObject, float damage)
    {
        EnemyTargetData enemy = GetEnemyData(hitObject);
        if (enemy == null || enemy.isDead) return;

        if (enemy.isArmor && enemy.currentArmor > 0)
        {
            enemy.currentArmor -= damage;
            if (enemy.currentArmor < 0)
            {
                enemy.currentHealth += enemy.currentArmor; 
                enemy.currentArmor = 0;
            }
        }
        else
        {
            enemy.currentHealth -= damage;
        }

        GameEvents.EnemyDamaged(enemy.enemyGameObject, Mathf.Max(0, enemy.currentHealth), enemy.currentArmor);

        if (enemy.currentHealth > 0)
        {
            if (enemy.stateMachine != null) enemy.stateMachine.AlertAndChasePlayer();
            return;
        }

        Die(enemy);
    }

    private void Die(EnemyTargetData enemy)
    {
        enemy.isDead = true;

        if (enemy.knockbackRoutine != null)
        {
            StopCoroutine(enemy.knockbackRoutine);
            enemy.knockbackRoutine = null;
        }

        GameEvents.EnemyKilled(enemy.scoreValue);       
        GameEvents.EnemyDied(enemy.enemyGameObject);     

        enemy.enemyGameObject.SetActive(false);
    }

    private void HandleKnockback(Vector3 pos, float force, float radius, float upward, GameObject target)
    {
        EnemyTargetData enemy = GetEnemyData(target);
        if (enemy == null || enemy.isDead) return;

        if (enemy.agent != null) enemy.agent.enabled = false;

        if (enemy.rb != null)
        {
            enemy.rb.isKinematic = false;
            enemy.rb.AddExplosionForce(force, pos, radius, upward, ForceMode.Impulse);
        }

        if (enemy.knockbackRoutine != null) StopCoroutine(enemy.knockbackRoutine);
        enemy.knockbackRoutine = StartCoroutine(RestoreNavigationRoutine(enemy));
    }

    private IEnumerator RestoreNavigationRoutine(EnemyTargetData enemy)
    {
        yield return new WaitForSeconds(0.8f);

        if (enemy.rb != null)
        {
            while (enemy.rb != null && enemy.rb.velocity.magnitude > 0.2f)
                yield return null;

            if (enemy.rb != null)
            {
                enemy.rb.velocity = Vector3.zero;
                enemy.rb.angularVelocity = Vector3.zero;
                enemy.rb.isKinematic = true;
            }
        }

        if (enemy.agent != null && !enemy.isDead)
        {
            enemy.agent.enabled = true;

            if (NavMesh.SamplePosition(enemy.enemyGameObject.transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                enemy.agent.Warp(hit.position);
            else
                Debug.LogWarning($" {enemy.enemyGameObject.name} landed far on nave mesh");
        }

        enemy.knockbackRoutine = null;
    }

  
    private EnemyTargetData GetEnemyData(GameObject target)
    {
        if (target == null) return null;

      
        Transform curr = target.transform;
        while (curr != null)
        {
            if (enemyLookup.TryGetValue(curr.gameObject, out var data)) return data;
            curr = curr.parent;
        }
        return null;
    }
}