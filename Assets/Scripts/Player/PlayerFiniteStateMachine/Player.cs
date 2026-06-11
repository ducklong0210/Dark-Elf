using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public static Player instance;

    [Header("Movement Stats")] public float runSpeed;
    public float jumpForce;
    public float jumpCutMultiplier = 0.5f; // Hệ số giảm lực nhảy khi thả nút nhảy

    [Header("Input Variables")]
    // Lưu trữ việc người chơi đang bấm gì để các State đọc và xử lý
    public Vector2 moveInput;

    public bool runPressed;
    public bool jumpPressed;
    public bool jumpReleased;
    public bool attackPressed;
    public bool hurtPressed;
    public bool kickPressed;

    [Header("Attack")] public bool isAttacking;

    [Header("Gravity")]
    // Trọng lực thay đổi để tạo cảm giác nhảy mượt thay vì chỉnh trong inspector
    public float normalGravity;

    public float jumpGravity;
    public float fallGravity;

    [Header("State Machine")]
    // Các trạng thái của nhân vật trong FSM
    public PlayerStateMachine stateMachine;
    public GameObject CFXR;

    public PlayerIdleState idleState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerRunState runState { get; private set; }
    public PlayerAttackState attackState { get; private set; }
    public PlayerKickState kickState { get; private set; }
    public PlayerHurtState hurtState { get; private set; }
    public PlayerDeathState deathState { get; private set; }

    [Header("Components")] public Rigidbody2D rb { get; private set; }
    public CapsuleCollider2D playerCollider { get; private set; }
    public Animator anim { get; private set; }
    public Core core { get; private set; }
    public BoxCollider2D MovementCollider { get; private set; }
    public PlayerHealth playerHealth { get; private set; }
    public AudioManager audioManager { get; private set; }

    public TutorialManager tutorialManager { get; private set; }

    // Khởi tạo các component
    private void Awake()
    {
        // khởi taạo intance
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<CapsuleCollider2D>();
        MovementCollider = GetComponent<BoxCollider2D>();
        playerHealth = GetComponent<PlayerHealth>();
        // audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
        core = GetComponentInChildren<Core>();
        stateMachine = new PlayerStateMachine();
        // Khởi tạo các state
        idleState = new PlayerIdleState(this, stateMachine);
        jumpState = new PlayerJumpState(this, stateMachine);
        runState = new PlayerRunState(this, stateMachine);
        attackState = new PlayerAttackState(this, stateMachine, GetComponentInChildren<Weapon>(true));
        kickState = new PlayerKickState(this, stateMachine);
        hurtState = new PlayerHurtState(this, stateMachine);
        deathState = new PlayerDeathState(this, stateMachine);
    }

    // Thiết lập trạng thái ban đầu cho player
    private void Start()
    {
        stateMachine.Initialize(idleState);
    }

    private void Update()
    {
        core.LogicUpdate();
        stateMachine.CurrentState.Update();
        HandleAnimation();
    }

    private void FixedUpdate()
    {
        //xử lý vật lý của trạng thái hiện tại
        stateMachine.CurrentState.FixedUpdate();
    }

    // Được gọi tự động bởi Combat
    public void OnTakeDamage(int damage)
    {
        if (playerHealth.currentHealthHP <= 0) return;
        playerHealth.TakeDamage(damage);
        GameObject blood =Instantiate(CFXR, transform.position, Quaternion.identity, this.transform);
        blood.SetActive(true); 
        if (playerHealth.currentHealthHP > 0 && hurtState != null)
        {
            stateMachine.ChangeState(hurtState);
            // CFXR.SetActive(false);
        }
        else
            stateMachine.ChangeState(deathState);
            // Destroy(gameObject,1f);
    }

    private void HandleAnimation()
    {
        anim.SetBool("isGrounded", core.CollisionSenses.Ground);
        anim.SetFloat("yVelocity", core.Movement.CurrentVelocity.y);
    }

    public void ApplyVariableGravity()
    {
        if (rb.linearVelocity.y < -0.1f)
            rb.gravityScale = fallGravity;
        else if (rb.linearVelocity.y > 0.1f)
            rb.gravityScale = jumpGravity;
        else
            rb.gravityScale = normalGravity;
    }

    public void SaveDataPlayer()
    {
        SaveManager.instance.currentPlayerData.x = transform.position.x;
        SaveManager.instance.currentPlayerData.y = transform.position.y;
        SaveManager.instance.currentPlayerData.z = transform.position.z;
        SaveDataPlayerInMemory();
        // lưu lại data
        SaveManager.instance.SavePlayerData();
        Debug.Log("Lưu daata thành công");
    }

    public void SaveDataPlayerInMemory()
    {
        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            SaveManager.instance.currentPlayerData.currentHP = playerHealth.currentHealthHP;
            SaveManager.instance.currentPlayerData.currentMP = playerHealth.currentHealthMP;
            if (CoinManager.instance != null)
            {
                SaveManager.instance.currentPlayerData.coins = CoinManager.instance.GetCoin();
            }
            if (DiamonManager.instance != null)
            {
                SaveManager.instance.currentPlayerData.diamons = DiamonManager.instance.GetDiamon();
            }
            SaveManager.instance.currentPlayerData.level = SceneManager.GetActiveScene().buildIndex;
            Debug.Log("Lưu dữ liệu Player vào bộ nhớ tạm thành công");
        }
    }
}