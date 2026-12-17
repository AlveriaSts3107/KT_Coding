using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Баланс")]
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float dashSpeed = 18f;
    [SerializeField] float dashDuration = 0.15f;

    [Header("Связи")]
    [SerializeField] DashCooldown cooldown;

    public float MoveSpeed { get => moveSpeed; set => moveSpeed = value; }

    Rigidbody rb;
    Vector2 moveInput;
    bool dashRequested;

    void Awake() => rb = GetComponent<Rigidbody>();

    void FixedUpdate()
    {
        if (rb is null) return;

        if (!cooldown.IsDashing)
        {
            Vector3 v = new Vector3(moveInput.x, 0, moveInput.y) * moveSpeed;
            rb.linearVelocity = new Vector3(v.x, rb.linearVelocity.y, v.z);
        }

        if (dashRequested && cooldown.TryDash())
        {
            dashRequested = false;
            Vector3 dir = new Vector3(moveInput.x, 0, moveInput.y);
            if (dir.sqrMagnitude < 0.01f) dir = transform.forward;
            dir.Normalize();
            rb.linearVelocity = new Vector3(dir.x * dashSpeed, rb.linearVelocity.y, dir.z * dashSpeed);
            cooldown.BeginDash(dashDuration);
        }
    }

    // Имена совпадают с именами действий Input System — вызовы приходят оттуда
    public void OnMove(InputAction.CallbackContext ctx) => moveInput = ctx.ReadValue<Vector2>();
    public void OnDash(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) dashRequested = true;   // в кулдауне TryDash() вернёт false — нажатие уйдёт в никуда
    }

    // Реакция на конец раунда — сам решает, как отреагировать. Вызывается событием.
    public void DisableControl() => enabled = false;
}