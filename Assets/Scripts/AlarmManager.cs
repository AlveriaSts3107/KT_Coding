// Assets/Scripts/Warehouse/AlarmLamp.cs
using System.Collections;
using UnityEngine;

public class AlarmLamp : MonoBehaviour
{
    [SerializeField] private Color _calmColor = Color.white;
    [SerializeField] private Color _alarmColor = Color.red;
    [SerializeField] private float _alarmDuration = 3f;
    [SerializeField] private float _blinkInterval = 0.25f;

    private Renderer _renderer;
    private Coroutine _alarmRoutine;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        if (_renderer != null)
            _renderer.material.color = _calmColor;
    }

    private void OnEnable()
    {
        SecurityCamera camera = FindFirstObjectByType<SecurityCamera>();
        if (camera != null)
            camera.PlayerDetected += StartAlarm;
    }

    private void OnDisable()
    {
        SecurityCamera camera = FindFirstObjectByType<SecurityCamera>();
        if (camera != null)
            camera.PlayerDetected -= StartAlarm;
    }

    public void StartAlarm()
    {
        if (_alarmRoutine != null)
            StopCoroutine(_alarmRoutine); // повторное обнаружение: перезапуск, не вторая корутина

        _alarmRoutine = StartCoroutine(AlarmSequence());
    }

    private IEnumerator AlarmSequence()
    {
        float elapsed = 0f;
        while (elapsed < _alarmDuration)
        {
            _renderer.material.color = _alarmColor;
            yield return new WaitForSeconds(_blinkInterval);
            _renderer.material.color = _calmColor;
            yield return new WaitForSeconds(_blinkInterval);
            elapsed += _blinkInterval * 2f;
        }

        _renderer.material.color = _calmColor;
        _alarmRoutine = null; // ссылка обнулена после завершения — требование к оформлению
    }
}