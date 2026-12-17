using UnityEngine;

public class DashCooldown : MonoBehaviour
{
    [Header("Баланс")]
    [SerializeField] float cooldownSeconds = 2f;

    float cooldownRemaining;
    public bool IsDashing { get; private set; }

    void Update() => cooldownRemaining = Mathf.Max(0, cooldownRemaining - Time.deltaTime);

    public bool TryDash() => cooldownRemaining <= 0f && !IsDashing;

    public void BeginDash(float duration)
    {
        IsDashing = true;
        cooldownRemaining = cooldownSeconds;       // 2 с кулдауна начинаются вместе с рывком
        Invoke(nameof(EndDash), duration);
    }

    void EndDash() => IsDashing = false;
}