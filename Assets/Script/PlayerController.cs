using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float animationFPS = 8f;
    [SerializeField] private Sprite[] upFrames;
    [SerializeField] private Sprite[] downFrames;
    [SerializeField] private Sprite[] leftFrames;
    [SerializeField] private Sprite[] rightFrames;
    [SerializeField] private Sprite[] idleUpFrames;
    [SerializeField] private Sprite[] idleDownFrames;
    [SerializeField] private Sprite[] idleLeftFrames;
    [SerializeField] private Sprite[] idleRightFrames;
    public GameManager myGameManager;
    

#if ENABLE_INPUT_SYSTEM
    [SerializeField] private InputActionReference moveAction;
#endif

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 input;
    private Vector2 facingDir = Vector2.down;
    private Sprite[] activeFrames;
    private int activeFrameIndex;
    private float frameTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (rb == null)
        {
            Debug.LogWarning("PlayerController necesita un Rigidbody2D en el mismo GameObject para moverse correctamente.");
        }
        if (sr == null)
        {
            Debug.LogWarning("PlayerController necesita un SpriteRenderer en el mismo GameObject para mostrar sprites de dirección.");
        }
    }

    private void Start()
    {
        if (sr != null)
        {
            SetActiveFrames(GetIdleFramesForDir(facingDir));
        }
        myGameManager = FindObjectOfType<GameManager>();

    }

#if ENABLE_INPUT_SYSTEM
    private void OnEnable()
    {
        if (moveAction != null)
        {
            moveAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.action.Disable();
        }
    }
#endif

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (moveAction != null)
        {
            input = moveAction.action.ReadValue<Vector2>();
        }
        else
        {
            input = ReadWASDKeys();
        }
#else
        input = ReadWASDKeys();
#endif
        input = Vector2.ClampMagnitude(input, 1f);

        bool isMoving = input.sqrMagnitude > 0.01f;
        if (isMoving)
        {
            facingDir = input;
        }

        SetDirectionalFrames(isMoving);
        AdvanceAnimation(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            rb.MovePosition(rb.position + input * moveSpeed * Time.fixedDeltaTime);
        }
        else
        {
            transform.Translate((Vector3)input * moveSpeed * Time.fixedDeltaTime, Space.World);
        }
    }

    private Vector2 ReadWASDKeys()
    {
        float x = 0f;
        float y = 0f;

#if ENABLE_INPUT_SYSTEM
        // Use the new Input System to read keyboard state safely
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed) x += 1f;
            if (kb.wKey.isPressed) y += 1f;
            if (kb.sKey.isPressed) y -= 1f;
        }
#else
        if (Input.GetKey(KeyCode.A)) x -= 1f;
        if (Input.GetKey(KeyCode.D)) x += 1f;
        if (Input.GetKey(KeyCode.W)) y += 1f;
        if (Input.GetKey(KeyCode.S)) y -= 1f;
#endif

        return new Vector2(x, y);
    }

    private void SetDirectionalFrames(bool isMoving)
    {
        Sprite[] nextFrames;

        if (isMoving)
        {
            if (Mathf.Abs(facingDir.x) > Mathf.Abs(facingDir.y))
            {
                nextFrames = facingDir.x > 0 ? rightFrames : leftFrames;
            }
            else
            {
                nextFrames = facingDir.y > 0 ? upFrames : downFrames;
            }
        }
        else
        {
            nextFrames = GetIdleFramesForDir(facingDir);
        }

        SetActiveFrames(nextFrames);
    }

    private Sprite[] GetIdleFramesForDir(Vector2 dir)
    {
        // Escoge idle según la última dirección; cae al idleDown si no hay frames configurados.
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            return dir.x > 0 ? (idleRightFrames?.Length > 0 ? idleRightFrames : idleDownFrames)
                              : (idleLeftFrames?.Length > 0 ? idleLeftFrames : idleDownFrames);
        }

        return dir.y > 0 ? (idleUpFrames?.Length > 0 ? idleUpFrames : idleDownFrames)
                         : (idleDownFrames?.Length > 0 ? idleDownFrames : idleUpFrames);
    }

    private void SetActiveFrames(Sprite[] frames)
    {
        if (sr == null || frames == null || frames.Length == 0)
        {
            return;
        }

        if (activeFrames != frames)
        {
            activeFrames = frames;
            activeFrameIndex = 0;
            frameTimer = 0f;
            sr.sprite = activeFrames[activeFrameIndex];
        }
    }

    private void AdvanceAnimation(float deltaTime)
    {
        if (sr == null || activeFrames == null || activeFrames.Length == 0 || animationFPS <= 0f)
        {
            return;
        }

        frameTimer += deltaTime;
        float frameDuration = 1f / animationFPS;
        if (frameTimer >= frameDuration)
        {
            int steps = Mathf.FloorToInt(frameTimer / frameDuration);
            frameTimer -= steps * frameDuration;
            activeFrameIndex = (activeFrameIndex + steps) % activeFrames.Length;
            sr.sprite = activeFrames[activeFrameIndex];
        }
    }

    void OnTriggerEnter2D(Collider2D collision) { 
        if (collision.CompareTag("ItemGood")) {
            Destroy(collision.gameObject);
            myGameManager.AddScore();
        }
        else if (collision.CompareTag("Enemy")) {
            PlayerDeath();
        }
    }
    public void PlayerDeath() {
        // Reproduce un sonido de muerte si hay un AudioSource asignado
        var audio = GetComponent<AudioSource>();
        if (audio != null && audio.clip != null) {
            audio.Play();
        }
        if (myGameManager != null) {
            myGameManager.ShowGameOver();
        }
        // Opcional: deshabilitar movimiento tras muerte
        input = Vector2.zero;
        enabled = false; // desactiva este controlador para congelar al jugador
    }
}