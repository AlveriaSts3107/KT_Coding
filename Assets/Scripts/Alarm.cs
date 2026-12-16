using UnityEngine;
using System.Collections;

public class AlarmLight : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color calmColor = Color.green;
    [SerializeField] private Color alarmColor = Color.red;
    [SerializeField] private float blinkSpeed = 5f;

    private Coroutine blinkCoroutine;

    void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = calmColor;
    }

    // Вызывается из AlarmManager
    public void StartBlinking()
    {
        // Если уже мигаем, просто перезапускаем (сбрасываем)
        if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
        blinkCoroutine = StartCoroutine(BlinkRoutine());
    }

    public void StopBlinking()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
        spriteRenderer.color = calmColor; // Возвращаем спокойный цвет
    }

    private IEnumerator BlinkRoutine()
    {
        bool isRed = false;
        while (true) // Бесконечный цикл, пока менеджер не остановит
        {
            isRed = !isRed;
            spriteRenderer.color = isRed ? alarmColor : calmColor;
            yield return new WaitForSeconds(1f / blinkSpeed);
        }
    }
}