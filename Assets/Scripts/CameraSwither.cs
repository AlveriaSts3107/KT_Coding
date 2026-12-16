// Assets/Scripts/Warehouse/CameraSwitcher.cs
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    private const string ToggleKey = "f";

    private SecurityCamera _securityCamera;

    private void Awake()
    {
        _securityCamera = GetComponent<SecurityCamera>();
        if (_securityCamera == null)
        {
            Debug.LogError($"[CameraSwitcher] На объекте {gameObject.name} нет SecurityCamera.", this);
            enabled = false;
            return;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(ToggleKey))
            _securityCamera.SetEnabled(!_securityCamera.IsEnabled);
    }
}