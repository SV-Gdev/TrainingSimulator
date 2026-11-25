using UnityEngine;

/// <summary>
/// Put this on ANY enemy prefab. When the enemy spawns it announces itself through
/// GameEvents - EnemyHealthManager picks it up automatically. New enemy type = new prefab
/// with this component, no manager edits needed.
/// </summary>
public class EnemyRegistrar : MonoBehaviour
{
    [SerializeField] private bool isArmor = false;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float maxArmor = 50f;
    [SerializeField] private int scoreValue = 10;

    // Start (not OnEnable) so EnemyHealthManager has already subscribed.
    private void Start() => Register();

    // Pooled enemies: re-register when re-activated
    private bool started;
    private void OnEnable() { if (started) Register(); }

    private void Register()
    {
        started = true;
        GameEvents.EnemyRegisterRequested(new EnemyRegistration
        {
            enemy = gameObject,
            isArmor = isArmor,
            maxHealth = maxHealth,
            maxArmor = maxArmor,
            scoreValue = scoreValue
        });
    }

    private void OnDestroy() => GameEvents.EnemyUnregisterRequested(gameObject);
}