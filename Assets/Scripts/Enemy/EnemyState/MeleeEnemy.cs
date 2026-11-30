using UnityEngine;


public class MeleeEnemy : EnemyStateMachine
{
    [Header("Modular Attack Visual FX")]
    [Tooltip("Hit/slash/punch particle prefab.")]
    public GameObject punchParticlePrefab;

    [Tooltip("Fist bone. If empty, the effect spawns at the enemy's chest.")]
    public Transform punchSpawnPoint;

    public override void PerformAttack()
    {
        if (player == null) return;

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null)
            health.TakeDamage(attackDamage);
    }

    public void EnemyPunchDamageEvent()
    {
        if (punchParticlePrefab != null)
        {
            Vector3 spawnPosition = punchSpawnPoint != null ? punchSpawnPoint.position : transform.position + Vector3.up;
            Quaternion spawnRotation = punchSpawnPoint != null ? punchSpawnPoint.rotation : transform.rotation;

            GameObject spawnedFX = Instantiate(punchParticlePrefab, spawnPosition, spawnRotation);
            Destroy(spawnedFX, 1.5f);
        }

        if (IsCurrentlyAttacking && player != null)
        {
            float currentDist = Vector3.Distance(transform.position, player.position);

            if (currentDist <= attackRange + 0.5f)
            {
                PlayerHealth health = player.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    health.TakeDamage(attackDamage);
                   
                }
            }
        }
    }
}