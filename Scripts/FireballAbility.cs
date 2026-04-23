using UnityEngine;

/// <summary>
/// Spawns a projectile that travels forward and damages HealthSystem targets.
/// </summary>
public class FireballAbility : AbilityBase
{
    [Header("Fireball")]
    [SerializeField] private FireballProjectile projectilePrefab;
    [SerializeField] private Transform castPoint;
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private int damage = 25;
    [SerializeField] private float projectileLifetime = 3f;

    protected override bool Execute()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("FireballAbility: projectile prefab is missing.");
            return false;
        }

        Transform spawnPoint = castPoint != null ? castPoint : transform;

        FireballProjectile projectile = Instantiate(projectilePrefab, spawnPoint.position, spawnPoint.rotation);
        projectile.Initialize(damage, projectileSpeed, projectileLifetime, gameObject);

        return true;
    }
}
