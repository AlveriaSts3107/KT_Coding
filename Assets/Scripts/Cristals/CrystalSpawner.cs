using UnityEngine;
using UnityEngine.Events;

public class CrystalSpawner : MonoBehaviour
{
    [Header("Баланс")]
    [SerializeField] float spawnInterval = 2f;
    [SerializeField] int maxCrystals = 6;
    [SerializeField] Vector3 spawnExtents = new Vector3(4f, 0.5f, 4f);

    [Header("Префабы")]
    [SerializeField] GameObject crystalPrefab;
    [SerializeField] GameObject goldenPrefab;     // вариант префаба обычного

    [Header("Кому сообщить об исчезновении — RoundManager.ReportCollection")]
    [SerializeField] UnityEvent<int> onCrystalGone;

    float timer;
    int activeCount;

    void Update()
    {
        if (RoundManager.RoundEnded) return;       // после конца раунда не спавним

        timer -= Time.deltaTime;
        if (timer <= 0f && activeCount < maxCrystals)
        {
            Spawn();
            timer = spawnInterval;
        }
    }

    void Spawn()
    {
        // Локальная позиция → мировая через TransformPoint: работает при любом повороте и переносе
        Vector3 localPos = new Vector3(
            Random.Range(-spawnExtents.x, spawnExtents.x),
            spawnExtents.y,
            Random.Range(-spawnExtents.z, spawnExtents.z));

        Vector3 worldPos = transform.TransformPoint(localPos);

        bool golden = Random.value < 0.15f;
        var prefab = golden ? goldenPrefab : crystalPrefab;
        var go = Instantiate(prefab, worldPos, Quaternion.identity, transform);
        var c = go.GetComponent<Crystal>(); if (c != null && onCrystalGone != null) c.onCollected.AddListener(onCrystalGone.Invoke);

        if (c != null && onCrystalGone != null)
            c.onCollected.AddListener(onCrystalGone.Invoke);

        activeCount++;
    }

    // Реакция на конец раунда — сам решает: просто выключиться
    public void StopSpawning() => enabled = false;

    // Вызывается событием кристалла (0 очков при Disappear, points при сборе)
    public void OnCrystalGone(int _) => activeCount = Mathf.Max(0, activeCount - 1);
}