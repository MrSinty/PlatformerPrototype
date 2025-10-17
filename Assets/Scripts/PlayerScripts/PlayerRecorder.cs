using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FrameData
{
    public float time;
    public Vector2 position;
    public Vector2 velocity;
    public bool isJumping;
}

public class PlayerRecorder : MonoBehaviour
{
    public Rigidbody2D rb;
    public PlayerController controller; // твой скрипт управления
    public bool isRecording = false;

    public List<FrameData> recordedFrames = new();

    private float timeElapsed = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
    }
    void FixedUpdate()
    {
        if (!isRecording) return;

        timeElapsed += Time.fixedDeltaTime;

        recordedFrames.Add(new FrameData
        {
            time = timeElapsed,
            position = rb.position,
            velocity = rb.linearVelocity,
            isJumping = controller.IsJumping
        });
    }

    public void StartRecording()
    {
        recordedFrames.Clear();
        timeElapsed = 0f;
        isRecording = true;
    }

    public void StopRecording()
    {
        isRecording = false;
    }
}