// Assets/_Project/Scripts/PlayerController.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Баланс")]
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float dashSpeed = 18f;
    [SerializeField] float dashDuration = 0.15f;
    [SerializeField] float dashCooldown = 2f;

    public float MoveSpeed { get => moveSpeed; set => moveSpeed = value; }

    Rigidbody rb;
    Vector2 moveInput;
    float dashCooldownRemaining;
    bool dashing;
    float dashTimer;

    void Awake() => rb = GetComponent<Rigidbody>();

    void Update()
    {
        // Старый Input Manager — работает в любом проекте, без пакетов и PlayerInput.
        // WASD + стрелки: Input.GetAxis даёт значения -1..1 по обеим осям.
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // Кулдаун рывка — убывает в Update, не зависит от FixedUpdate.
        if (dashCooldownRemaining > 0f) dashCooldownRemaining -= Time.deltaTime;

        // Рывок: только по нажатию (не по удержанию), в кулдауне нажатие просто игнорируется.
        if (Input.GetButtonDown("Dash") && dashCooldownRemaining <= 0f && !dashing)
            BeginDash();

        if (dashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f) dashing = false;
        }
    }

    void FixedUpdate()
    {
        if (rb is null) return;

        // Обычное движение — физика, упирается в стены и толкает предметы (Rigidbody).
        if (!dashing)
        {
            Vector3 v = new Vector3(moveInput.x, 0, moveInput.y) * moveSpeed;
            rb.linearVelocity = new Vector3(v.x, rb.linearVelocity.y, v.z);
        }
        // Во время рывка скорость уже задана в BeginDash(), здесь ничего не трогаем.
    }

    void BeginDash()
    {
        dashing = true;
        dashTimer = dashDuration;
        dashCooldownRemaining = dashCooldown;          // 2 с — и рывок, и кулдаун

        Vector3 dir = new Vector3(moveInput.x, 0, moveInput.y);
        if (dir.sqrMagnitude < 0.01f) dir = transform.forward;
        dir.Normalize();

        rb.linearVelocity = new Vector3(dir.x * dashSpeed, rb.linearVelocity.y, dir.z * dashSpeed);
    }

    // Реакция на конец раунда — сам решает, как отреагировать.
    public void DisableControl() => enabled = false;
}