using UnityEngine;

public class SpeedBoost : MonoBehaviour
{
    float remaining;
    PlayerController pc;
    float baseSpeed;

    void Awake() => pc = GetComponent<PlayerController>();

    public void Apply(Crystal c)
    {
        remaining = c.BoostDuration;               // повторный подбор — отсчёт заново, не +=
        if (baseSpeed == 0f) baseSpeed = pc.MoveSpeed;
        pc.MoveSpeed = baseSpeed + c.BoostAmount;  // всегда base+5, а не base+5+5+5…
    }

    void Update()
    {
        if (remaining > 0)
        {
            remaining -= Time.deltaTime;
            if (remaining <= 0) pc.MoveSpeed = baseSpeed;
        }
    }
}