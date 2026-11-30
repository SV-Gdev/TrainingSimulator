using UnityEngine;


public class EnemyRegistrar : MonoBehaviour
{
    [SerializeField] private bool isArmor = false;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float maxArmor = 50f;
    [SerializeField] private int scoreValue = 10;

    private void Start() => Register();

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