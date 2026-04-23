using UnityEngine;

/// <summary>
/// Simple projectile that moves in a straight line and applies damage on hit.
/// </summary>
[RequireComponent(typeof(SphereCollider))]
public class FireballProjectile : MonoBehaviour
{
    private int damage;
    private float speed;
    private float lifeTimer;
    private GameObject owner;

    public void Initialize(int damageAmount, float moveSpeed, float lifetime, GameObject projectileOwner)
    {
        damage = damageAmount;
        speed = moveSpeed;
        lifeTimer = lifetime;
        owner = projectileOwner;
    }

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignore self-collision with owner.
        if (owner != null && other.gameObject == owner)
        {
            return;
        }

        HealthSystem targetHealth = other.GetComponent<HealthSystem>();
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
