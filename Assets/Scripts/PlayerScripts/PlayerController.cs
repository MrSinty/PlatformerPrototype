using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour, ITimeAffectable, IDamageable
{
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private ReplayManager replayManager;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;
    private float curSpeed = 5f;
    private float curJumpForce = 5f;
    [SerializeField] private GameObject groundCheck;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded = true;
    private bool isPaused = true;
    private float horizontalMovement;
    private bool isJumping = false;
    public bool IsJumping => isJumping;

    private Vector2 startRecordingPos;
    private Vector2 startPos;

    private PlayerInput playerInput;
    private Rigidbody2D body;
    private LevelTimer timer;

    private void Awake()
    {
        playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        playerInput.Player.Enable();
        timeManager.Register(this);
    }

    private void OnDisable()
    {
        playerInput.Player.Disable();
        timeManager.Unregister(this);
    }

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        curSpeed = speed;
        curJumpForce = jumpForce;

        timer = FindFirstObjectByType<LevelTimer>();

        StartCoroutine(StartGame(0.1f));
    }

    IEnumerator StartGame(float duration)
    {
        replayManager.SpawnGhost(body.position);

        yield return new WaitForSeconds(duration);

        timeManager.PauseTime();
        replayManager.StartRecording();
        startRecordingPos = body.position;
        startPos = body.position;
    }

    void Update()
    {
        horizontalMovement = Mathf.RoundToInt(playerInput.Player.Move.ReadValue<Vector2>().x);

        isGrounded = Physics2D.OverlapCircle(groundCheck.transform.position, 0.02f, groundLayer);

        if(playerInput.Player.Jump.triggered && isGrounded)
        {
            isJumping = true;
        }

    }

    void FixedUpdate()
    {
        var velocityX = curSpeed * horizontalMovement;
        body.linearVelocity = new Vector2(velocityX, body.linearVelocity.y);

        if (isJumping)
        {
            isJumping = false;
            body.linearVelocity = new Vector2(velocityX, curJumpForce);
        }
    }

    public void OnTimeScaleChanged(float newTimeScale)
    {
        isPaused = Mathf.Approximately(newTimeScale, 1f / TimeManager.ObjectTimeScale);

        if (isPaused)
        {
            ChangeScale(1f);
        }
        else
        {
            ChangeScale(0f);
        }
    }

    private void ChangeScale(float newScale)
    {
        curSpeed = speed * newScale;
        curJumpForce = jumpForce * newScale;
    }

    public void Die()
    {
        RestartPlayer();
        timer.ResetTimer();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeathTrigger"))
        {
            Die();
        }
        if (other.CompareTag("WinTrigger"))
            timer.ResetTimer();
    }

    public void RestartPlayer()
    {
        curSpeed = speed;
        curJumpForce = jumpForce;

        isJumping = false;

        body.linearVelocity = Vector2.zero;

        if (!isPaused)
            timeManager.PauseTime();

        MakePlayerRigid();

        transform.position = startPos;

        replayManager.StopRecordingAndStartAgain();
    }

    private void MakePlayerTransparent()
    {
        GetComponent<Collider2D>().isTrigger = true;
        body.bodyType = RigidbodyType2D.Kinematic;
    }

    private void MakePlayerRigid()
    {
        GetComponent<Collider2D>().isTrigger = false;
        body.bodyType = RigidbodyType2D.Dynamic;
    }
    
    public void StartGhost()
    {
        timeManager.ResumeTime();
        MakePlayerTransparent();

        replayManager.StopRecordingAndActivateGhost(startRecordingPos);
    }
}
