using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Shared HP component for player and enemies.
/// </summary>
public class HealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHP = 100;
    [SerializeField] private bool destroyOnDeath = true;

    [System.Serializable]
    public class IntEvent : UnityEvent<int, int> { }

    public UnityEvent OnDeath;
    public IntEvent OnHealthChanged;

    public int CurrentHP { get; private set; }
    public int MaxHP => maxHP;

    private void Awake()
    {
        CurrentHP = maxHP;
        OnHealthChanged?.Invoke(CurrentHP, maxHP);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHP <= 0) return;

        CurrentHP = Mathf.Max(0, CurrentHP - amount);
        OnHealthChanged?.Invoke(CurrentHP, maxHP);

        if (CurrentHP == 0)
        {
            OnDeath?.Invoke();
            if (destroyOnDeath)
            {
                Destroy(gameObject);
            }
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || CurrentHP <= 0) return;

        CurrentHP = Mathf.Min(maxHP, CurrentHP + amount);
        OnHealthChanged?.Invoke(CurrentHP, maxHP);
    }
}
