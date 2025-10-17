using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class SawMovement : MonoBehaviour, ITimeAffectable
{
    [Header("Movement")]
    [Tooltip("Скорость")]
    public float speed = 3f;
    [Tooltip("Полная длина пути, по которой движется пила от центра в обе стороны")]
    public float travelLength = 4f;
    [Tooltip("Двигаться по X (true) или по Y (false)")]
    public bool horizontal = true;
    [Tooltip("Если true позиция задаётся в локальных координатах объекта")]
    public bool localSpace = true;
    [Tooltip("Если true отображает путь движения пилы")]
    public bool ShowDebug = true;

    [Header("Collision / Damage")]
    [Tooltip("Тег объекта-игрока")]
    public string playerTag = "Player";
    [Tooltip("Если true коллайдер должен быть Trigger")]
    public bool useTrigger = true;

    [Header("Time System")]
    [Tooltip("Если задан, считание deltaTime для пилы будет умножаться на timeManager.globalTimeScale (если != 1)")]
    public TimeManager timeManager; // ScriptableObject, опционально

    // внутренности
    private Rigidbody2D rb;
    private Vector2 startPos;
    private Vector2 dir; // направление движения (нормализованное)
    private float halfLength;
    private int dirSign = 1;
    private bool isPaused = false;
    private float timeFreezeMult = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic; // управляем движением вручную через MovePosition

        // Настройка коллайдера
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = useTrigger;

        halfLength = travelLength * 0.5f;
        startPos = localSpace ? (Vector2)transform.localPosition : (Vector2)transform.position;
        dir = horizontal ? Vector2.right : Vector2.up;
    }

    private void OnEnable()
    {
        // TrySubscribeTimeManager(true);
        timeManager.Register(this);
    }

    private void OnDisable()
    {
        // TrySubscribeTimeManager(false);
        timeManager.Unregister(this);
    }

    private void TrySubscribeTimeManager(bool subscribe)
    {
        if (timeManager == null) return;

        // Пытаемся найти событие Action<float> OnTimeScaleChanged и подписаться (если есть).
        var ev = timeManager.GetType().GetField("OnTimeScaleChanged", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
        if (ev != null)
        {
            // это поле, но может быть null; мы не станем инжектить делегаты через reflection чтобы не создавать ошибки.
            // вместо этого проверим наличие метода Register/Unregister
        }

        var reg = timeManager.GetType().GetMethod(subscribe ? "Register" : "Unregister",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        if (reg != null)
        {
            try
            {
                // Register/Unregister ожидают ITimeAffectable в некоторых реализациях
                reg.Invoke(timeManager, new object[] { (ITimeAffectable)this });
            }
            catch
            {
                // безопасно игнорируем любые ошибки — не критично
            }
        }
    }

    private void FixedUpdate()
    {
        // Узнаём dt: если timeManager задан — используем его глобальный масштаб (если он есть),
        // но пила должна подчиняться глобальному времени (иначе она не замедляется).
        if (timeManager == null) return;
        float dt = Time.fixedDeltaTime;
        
        // if (timeManager != null)
        // {
        //     // если TimeManager предоставляет GetDeltaTime, можно использовать:
        //     // но мы не знаем сигнатуру, поэтому читаем поле globalTimeScale напрямую (если есть)
        //     var gmField = timeManager.GetType().GetField("globalTimeScale", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        //     if (gmField != null)
        //     {
        //         float g = (float)gmField.GetValue(timeManager);
        //         dt *= g;
        //     }
        //     else
        //     {
        //         // fallback: если есть метод GetDeltaTime(bool)
        //         var getDt = timeManager.GetType().GetMethod("GetDeltaTime", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        //         if (getDt != null)
        //         {
        //             // вызовем с isPlayer:false
        //             try
        //             {
        //                 object res = getDt.Invoke(timeManager, new object[] { false });
        //                 if (res is float f) dt = f; // если метод вернул уже dt
        //             }
        //             catch { /* ignore */ }
        //         }
        //     }
        // }

        if (isPaused) return;

        // вычисляем текущее смещение от стартовой позиции
        Vector2 worldStart = localSpace ? (Vector2)transform.parent.TransformPoint(startPos) : startPos;
        Vector2 currentTarget = worldStart + dir * (dirSign * halfLength);

        // двигаем вдоль оси с ping-pong логикой
        Vector2 curPos = rb.position;
        Vector2 toTarget = currentTarget - curPos;
        float step = speed * dt * timeFreezeMult;

        if (toTarget.magnitude <= step * 1.05f)
        {
            // достижение конца — переключаем направление и "перепрыгиваем" остаток
            dirSign *= -1;
            // вычислим новый целевой
            Vector2 newTarget = worldStart + dir * (dirSign * halfLength);
            // переместим к next pos корректно
            Vector2 nextPos = Vector2.MoveTowards(curPos, newTarget, step - toTarget.magnitude);
            rb.MovePosition(nextPos);
        }
        else
        {
            // обычное движение
            Vector2 next = Vector2.MoveTowards(curPos, currentTarget, step);
            rb.MovePosition(next);
        }
    }

    public void OnTimeScaleChanged(float newTimeScale)
    {
        isPaused = Mathf.Approximately(newTimeScale, 1f / TimeManager.ObjectTimeScale);

        if (isPaused)
        {
            timeFreezeMult = 0.0f;
        }
        else
        {
            timeFreezeMult = 1.0f;
        }

    }

    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     TryDealDamage(other);
    // }

    // private void OnCollisionEnter2D(Collision2D collision)
    // {
    //     TryDealDamage(collision.collider);
    // }

    private void TryDealDamage(Collider2D other)
    {
        if (other == null) return;

        var dmg = other.GetComponent<IDamageable>();
        if (dmg != null)
        {
            dmg.Die();
            return;
        }

        // если есть Player тег — попытаемся вызвать Die методом
        if (!string.IsNullOrEmpty(playerTag) && other.CompareTag(playerTag))
        {
            // попробуем компонент PlayerHealth / PlayerController / метод Die()
            var ph = other.GetComponent<MonoBehaviour>();
            if (ph != null)
            {
                // сначала стандартный поиск компонента, который может иметь Die()
                var dieComp = other.GetComponent("PlayerHealth") as IDamageable;
                if (dieComp != null)
                {
                    dieComp.Die();
                    return;
                }

                // fallback — SendMessage на объект (необязательно)
                other.SendMessage("Die", SendMessageOptions.DontRequireReceiver);
            }
        }
    }

    // Визуализация пути пилы в редакторе
    private void OnDrawGizmosSelected()
    {
        if (ShowDebug)
        {
            Gizmos.color = Color.red;

            Vector3 sPos = localSpace ? (transform.parent ? transform.parent.TransformPoint(startPos) : (Vector3)startPos) : transform.position;
            Vector3 a = sPos + (horizontal ? transform.right : transform.up) * (travelLength * 0.5f);
            Vector3 b = sPos - (horizontal ? transform.right : transform.up) * (travelLength * 0.5f);

            Gizmos.DrawLine(a, b);
            Gizmos.DrawWireSphere(a, 0.1f);
            Gizmos.DrawWireSphere(b, 0.1f);
        }

    }
}