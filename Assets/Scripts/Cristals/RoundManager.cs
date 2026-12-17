using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{
    [Header("Баланс")]
    [SerializeField] float roundDuration = 60f;

    [Header("События раунда — на них подписываются персонаж и площадка")]
    public UnityEvent OnRoundEnded;
    public UnityEvent<int> OnTimeTick;          // каждую секунду: оставшееся время

    float remaining;
    int score;
    float tickTimer;

    public static bool RoundEnded { get; private set; }

    void Awake() => RoundEnded = false;

    void Update()
    {
        if (RoundEnded) return;

        remaining -= Time.deltaTime;
        tickTimer += Time.deltaTime;

        if (tickTimer >= 1f)
        {
            tickTimer = 0f;
            int sec = Mathf.CeilToInt(remaining);
            Debug.Log($"Осталось: {sec} с");
            OnTimeTick.Invoke(sec);
        }

        if (remaining <= 0f) EndRound();
    }

    // Единственный вход для счёта — событие от собирающего. Ссылок на кристаллы нет.
    public void ReportCollection(int points)
    {
        if (RoundEnded) return;
        score += points;
        Debug.Log($"Счёт: {score}");
    }

    void EndRound()
    {
        RoundEnded = true;
        Debug.Log($"Итоговый счёт: {score}");
        OnRoundEnded.Invoke();                   // объявляет раунд; кто как реагирует — его дело
    }
}