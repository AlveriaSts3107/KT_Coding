using UnityEngine;
using UnityEngine.Events;

public enum CrystalType { Regular, Golden }

public class Crystal : MonoBehaviour
{
    [Header("Баланс")]
    [SerializeField] CrystalType type = CrystalType.Regular;
    [SerializeField] int points = 1;
    [SerializeField] float growTime = 0.5f;
    [SerializeField] float lifeTime = 8f;
    [SerializeField] float blinkStart = 2f;
    [SerializeField] float rotationSpeed = 60f;   // град/с
    [SerializeField] float speedBoost = 5f;
    [SerializeField] float boostDuration = 5f;

    [Header("Кому сообщить о сборе — сюда в инспекторе вешается RoundManager.ReportCollection")]
    [SerializeField] UnityEvent<int> onCollected;

    float age;
    bool collected;
    Vector3 baseScale;

    public int Points => points;
    public bool IsGolden => type == CrystalType.Golden;
    public float BoostAmount => speedBoost;
    public float BoostDuration => boostDuration;

    void Awake() => baseScale = transform.localScale;

    void Update()
    {
        age += Time.deltaTime;

        // Рост: от точки до полного размера за growTime
        float t = Mathf.Clamp01(age / growTime);
        transform.localScale = Vector3.Lerp(Vector3.zero, baseScale, t);

        // Вращение — Time.deltaTime, не по кадрам
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0, Space.Self);

        // Мигание за blinkStart секунд до конца
        float remaining = lifeTime - age;
        if (remaining <= blinkStart && !collected)
        {
            float blink = Mathf.PingPong(Time.time * 8f, 1f);
            GetComponent<Renderer>().material.color = Color.Lerp(Color.white, Color.red, blink);
        }

        if (age >= lifeTime && !collected) Disappear();
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        var player = other.GetComponent<PlayerController>();
        if (player is null) return;

        collected = true;

        // О сборе сообщает тот, кто собирает: кристалл отдаёт очки, раунд слушает.
        // В инспекторе: onCollected → RoundManager.ReportCollection(int).
        if (onCollected != null) onCollected.Invoke(points);

        if (IsGolden)
        {
            var boost = player.GetComponent<SpeedBoost>();
            if (boost is null) boost = player.gameObject.AddComponent<SpeedBoost>();
            boost.Apply(this);                     // второй золотой — таймер заново
        }

        // Площадка узнаёт об исчезновении тем же событием — отдельным вызовом не нужно:
        // исчез = собран, а если пропал по времени — см. Disappear().
        Destroy(gameObject);
    }

    void Disappear()
    {
        if (onCollected != null) onCollected.Invoke(0);   // сигнал площадке: кристалл ушёл, 0 очков
        Destroy(gameObject);
    }
}