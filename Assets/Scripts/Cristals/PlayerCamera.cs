// Assets/_Project/Scripts/PlayerCamera.cs
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("За кем следим")]
    [SerializeField] Transform target;            // Player (объект с PlayerController)

    [Header("Баланс")]
    [SerializeField] Vector3 offset = new Vector3(0f, 12f, -8f); // позиция камеры относительно игрока
    [SerializeField] float lookAtHeight = 1.2f;   // точка прицела — чуть выше пола, на уровне груди
    [SerializeField] bool followRotation = false; // false — камера не вращается за игроком

    void LateUpdate()
    {
        if (target is null) return;

        // Позиция: всегда за игроком, в его мировом пространстве, но под фиксированным углом.
        // Не умножаем на поворот игрока — поэтому камера не скачет при рывке/повороте.
        transform.position = target.position + offset;

        // Взгляд — на точку чуть выше пола у игрока, а не на сам объект (иначе камера клюёт носом в пол).
        Vector3 lookPoint = target.position + new Vector3(0f, lookAtHeight, 0f);
        transform.LookAt(lookPoint);
    }
}