using UnityEngine;


public class Bullet : MonoBehaviour
{
    [SerializeField] private float timeToDestroy = 3f;
    [HideInInspector] public WeaponManager weapon;

    private float damage;
    private bool hasHit;

    private void OnEnable()
    {
        GameEvents.OnLevelCleared += HandleLevelEnd;
        GameEvents.OnVictory += HandleVictory;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelCleared -= HandleLevelEnd;
        GameEvents.OnVictory -= HandleVictory;
    }

    private void Start()
    {
       
        damage = weapon != null ? weapon.damage : 0f;
        Destroy(gameObject, timeToDestroy);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;
        if (collision.gameObject.CompareTag("Player")) return;
        hasHit = true;

        ContactPoint contact = collision.GetContact(0);
        GameEvents.BulletHit(contact.point, contact.normal, collision.gameObject);

      
        if (damage > 0f)
            GameEvents.EnemyDamageRequested(collision.gameObject, damage);

        Destroy(gameObject);
    }

    private void HandleLevelEnd(int level) => Destroy(gameObject);
    private void HandleVictory() => Destroy(gameObject);
}