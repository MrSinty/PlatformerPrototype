using System.Collections.Generic;
using UnityEngine;

public class PlayerGhost : MonoBehaviour, IDamageable, ITimeAffectable
{
    public Rigidbody2D rb;
    public List<FrameData> frames;

    private int currentFrame = 0;
    private float replayTime = 0f;
    private bool isDead = false;
    private bool isPaused = true;

    private LevelTimer timer;

    void Start()
    {
        StopGhost();
        timer = FindFirstObjectByType<LevelTimer>();
    }

    public void Init(Vector2 startPos)
    {
        transform.position = startPos;
    }

    void FixedUpdate()
    {
        if (isDead || frames == null || frames.Count == 0)
            return;

        replayTime += Time.fixedDeltaTime;

        // ищем ближайший кадр
        while (currentFrame < frames.Count - 1 && frames[currentFrame + 1].time < replayTime)
            currentFrame++;

        var frame = frames[currentFrame];

        rb.linearVelocity = frame.velocity;
    }

    public void Die()
    {
        rb.linearVelocity = Vector2.zero;

        RestartGhost();
        
        timer.ResetTimer();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeathTrigger"))
        {
            Die();
        }
    }

    public void OnTimeScaleChanged(float newTimeScale)
    {
        isPaused = Mathf.Approximately(newTimeScale, 1f / TimeManager.ObjectTimeScale);

        if (isPaused)
        {
            StopGhost();
        }
        else
        {
            ActivateGhost();
        }
    }

    void StopGhost()
    {
        rb.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Collider2D>().isTrigger = true;
    }

    void ActivateGhost()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        GetComponent<Collider2D>().isTrigger = false;
    }

    void RestartGhost()
    {
        replayTime = 0f;
        currentFrame = 0;
        frames.Clear();
        var player = FindFirstObjectByType<PlayerController>();
        player.RestartPlayer();
        StopGhost();
        transform.position = player.transform.position;
    }
}