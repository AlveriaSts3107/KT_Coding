// Assets/Scripts/Warehouse/SecurityCamera.cs
using System;
using System.Collections;
using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    public event Action PlayerDetected;

    [Header("Ссылки")]
    [SerializeField] private Transform _cameraHead;
    [SerializeField] private Collider2D _viewZone; // дочерний триггер, поворачивается вместе с головой

    [Header("Настройки патрулирования")]
    [SerializeField] private float _patrolAngle = 45f;
    [SerializeField] private float _rotationSpeed = 30f;
    [SerializeField] private float _pauseTime = 1f;

    private bool _isEnabled = true;
    private Coroutine _patrolRoutine;

    public bool IsEnabled => _isEnabled;

    private void Awake()
    {
        if (_cameraHead == null)
        {
            Debug.LogError($"[SecurityCamera] На объекте {gameObject.name} не назначена голова камеры.", this);
            enabled = false;
            return;
        }

        if (_viewZone != null)
            _viewZone.isTrigger = true;
    }

    private void OnEnable()
    {
        if (_isEnabled && _patrolRoutine == null)
            _patrolRoutine = StartCoroutine(PatrolLoop());
    }

    private void OnDisable()
    {
        if (_patrolRoutine != null)
        {
            StopCoroutine(_patrolRoutine);
            _patrolRoutine = null;
        }
    }

    // Физика шлёт OnTriggerEnter2D даже выключенному скрипту — проверяем флаг.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isEnabled) return;
        if (other.CompareTag("Player"))
            PlayerDetected?.Invoke();
    }

    public void SetEnabled(bool value)
    {
        _isEnabled = value;

        if (!value)
        {
            if (_patrolRoutine != null)
            {
                StopCoroutine(_patrolRoutine);
                _patrolRoutine = null;
            }
        }
        else if (_patrolRoutine == null)
        {
            _patrolRoutine = StartCoroutine(PatrolLoop());
        }
    }

    private IEnumerator PatrolLoop()
    {
        float startZ = _cameraHead.eulerAngles.z;
        float rightZ = NormalizeAngle(startZ + _patrolAngle);
        float leftZ = NormalizeAngle(startZ - _patrolAngle);

        while (true)
        {
            yield return RotateTo(rightZ);
            yield return new WaitForSeconds(_pauseTime);
            yield return RotateTo(leftZ);
            yield return new WaitForSeconds(_pauseTime);
        }
    }

    private IEnumerator RotateTo(float targetZ)
    {
        while (Mathf.Abs(Mathf.DeltaAngle(_cameraHead.eulerAngles.z, targetZ)) > 0.5f)
        {
            float step = _rotationSpeed * Time.deltaTime; // кадронезависимо
            _cameraHead.rotation = Quaternion.Euler(0f, 0f,
                Mathf.MoveTowardsAngle(_cameraHead.eulerAngles.z, targetZ, step));
            yield return null;
        }
        _cameraHead.rotation = Quaternion.Euler(0f, 0f, targetZ);
    }

    // 0..360, чтобы MoveTowardsAngle не прыгал через 0.
    private static float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle < 0f) angle += 360f;
        return angle;
    }
}