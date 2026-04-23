using UnityEngine;

/// <summary>
/// Base ability class with cooldown handling.
/// Inherit and implement Execute() for specific behavior.
/// </summary>
public abstract class AbilityBase : MonoBehaviour
{
    [Header("Ability")]
    [SerializeField] protected string abilityName = "Ability";
    [SerializeField] protected KeyCode activationKey = KeyCode.Q;
    [SerializeField] protected float cooldown = 3f;

    private float cooldownRemaining;

    public float CooldownRemaining => cooldownRemaining;
    public float CooldownDuration => cooldown;
    public float CooldownNormalized => cooldown <= 0f ? 0f : Mathf.Clamp01(cooldownRemaining / cooldown);

    protected virtual void Update()
    {
        if (cooldownRemaining > 0f)
        {
            cooldownRemaining -= Time.deltaTime;
            if (cooldownRemaining < 0f) cooldownRemaining = 0f;
        }

        if (Input.GetKeyDown(activationKey))
        {
            TryActivate();
        }
    }

    public bool TryActivate()
    {
        if (cooldownRemaining > 0f) return false;

        bool castSucceeded = Execute();
        if (castSucceeded)
        {
            cooldownRemaining = cooldown;
        }

        return castSucceeded;
    }

    /// <summary>
    /// Return true only if ability really casted.
    /// </summary>
    protected abstract bool Execute();
}
