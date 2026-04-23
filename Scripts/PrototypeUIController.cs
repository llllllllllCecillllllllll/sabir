using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lightweight UI: player HP text + fireball cooldown fill.
/// </summary>
public class PrototypeUIController : MonoBehaviour
{
    [SerializeField] private HealthSystem playerHealth;
    [SerializeField] private AbilityBase fireballAbility;
    [SerializeField] private Text hpText;
    [SerializeField] private Image cooldownFill;

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.AddListener(OnPlayerHealthChanged);
            OnPlayerHealthChanged(playerHealth.CurrentHP, playerHealth.MaxHP);
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.RemoveListener(OnPlayerHealthChanged);
        }
    }

    private void Update()
    {
        if (cooldownFill != null && fireballAbility != null)
        {
            cooldownFill.fillAmount = fireballAbility.CooldownNormalized;
        }
    }

    private void OnPlayerHealthChanged(int current, int max)
    {
        if (hpText != null)
        {
            hpText.text = $"HP: {current}/{max}";
        }
    }
}
