// Assets/Scripts/Warehouse/PlayerMover.cs
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 4f;
    [SerializeField] private float _rotationSpeed = 90f;

    private Rigidbody2D _rigidbody;
    private float _turnInput;
    private float _forwardInput;

    // Два действия. Привязки добавляются через AddBinding — путь <Keyboard>/d
    // корректен как binding path, а не как имя interaction.
    private InputAction _turnAction; // A/D: −1 / +1
    private InputAction _moveAction; // W/S: −1 / +1

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        if (_rigidbody == null)
        {
            Debug.LogError(
                $"[PlayerMover] На объекте {gameObject.name} нет Rigidbody2D. " +
                "Добавьте компонент: Add Component → Rigidbody2D. Скрипт отключён.",
                this);
            enabled = false;
            return;
        }

        _turnAction = new InputAction("Turn", InputActionType.Value, "float");
        _turnAction.AddBinding("<Keyboard>/a").WithProcessors("invert"); // влево = −1
        _turnAction.AddBinding("<Keyboard>/d");                         // вправо = +1

        _moveAction = new InputAction("Move", InputActionType.Value, "float");
        _moveAction.AddBinding("<Keyboard>/w");                         // вперёд = +1
        _moveAction.AddBinding("<Keyboard>/s").WithProcessors("invert");// назад = −1
    }

    private void OnEnable()
    {
        _turnAction.Enable();
        _moveAction.Enable();
    }

    private void OnDisable()
    {
        _turnAction.Disable();
        _moveAction.Disable();
    }

    private void Update()
    {
        // Чтение ввода — в Update (ритм кадров), применение — в FixedUpdate (ритм физики).
        _turnInput = _turnAction.ReadValue<float>();
        _forwardInput = _moveAction.ReadValue<float>();
    }

    private void FixedUpdate()
    {
        // Поворот на месте: Rigidbody2D.MoveRotation принимает float (градусы, ось Z).
        float angle = _turnInput * _rotationSpeed * Time.fixedDeltaTime;
        _rigidbody.MoveRotation(_rigidbody.rotation + angle);

        // «Вперёд» спрайта в 2D — его ось X (transform.right), не Z.
        Vector2 velocity = transform.right * (_forwardInput * _moveSpeed);
        _rigidbody.MovePosition(_rigidbody.position + velocity * Time.fixedDeltaTime);
    }
}