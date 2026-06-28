using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public static Player instance;

    [Header("Movement Stats")] public float runSpeed;
    public float jumpForce;
    public float jumpCutMultiplier = 0.5f; // Hệ số giảm lực nhảy khi thả nút nhảy

    [Header("Jump Assist Settings")]
    public float coyoteTime = 0.2f;
    public float jumpBufferTime = 0.2f;

    public float coyoteTimeCounter;
    public float jumpBufferTimeCounter;
    private bool lastJumpPressed;

    [Header("Input Variables")]
    // Lưu trữ việc người chơi đang bấm gì để các State đọc và xử lý
    public Vector2 moveInput;

    public bool runPressed;
    public bool jumpPressed;
    public bool jumpReleased;
    public bool attackPressed;
    public bool hurtPressed;
    public bool kickPressed;
    public bool rangedPressed;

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
    public PlayerDashState dashState { get; private set; }

    [Header("Dash Control")] public bool dashPressed;
    public float dashCooldown = 1.0f; // hồi chieu
    public float lastDashTime = -10f; // thời điểm bắt đầu hồi chiêu

    public GameObject dashEffect; // prefab bóng mờ
    public Material ghostMaterial; // material bóng mờ
    public float dashDelaySeconds; // Khoảng thời gian trễ giữa mỗi lần sinh ra 1 bóng mờ khi đang lướt
    private Coroutine dashCoroutine; // Quản lý luồng Coroutine tạo bóng mờ tàn ảnh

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
        dashState = new PlayerDashState(this, stateMachine);
    }

    // Thiết lập trạng thái ban đầu cho player
    private void Start()
    {
        stateMachine.Initialize(idleState);
    }

    private void Update()
    {
        core.LogicUpdate();

        // Cập nhật Coyote Time
        if (core.CollisionSenses.Ground)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // Cập nhật Jump Buffer
        if (jumpPressed)
        {
            jumpBufferTimeCounter = jumpBufferTime;
            jumpPressed = false; // Reset ngay để không bị kẹt khi nhấn giữ hoặc dùng nút UI
        }
        else
        {
            jumpBufferTimeCounter -= Time.deltaTime;
        }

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
        GameObject blood = Instantiate(CFXR, transform.position, Quaternion.identity, this.transform);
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
        if (playerHealth != null && playerHealth.currentHealthHP <= 0)
        {
            Debug.LogWarning("Không lưu khi nv die");
            return;
        }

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

    public void ResetPlayerState()
    {
        if (playerHealth != null)
        {
            if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
            {
                playerHealth.currentHealthHP = SaveManager.instance.currentPlayerData.currentHP;
                playerHealth.currentHealthMP = SaveManager.instance.currentPlayerData.currentMP;
            }

            playerHealth.UpdateUIHealth();
        }
    }

    // Dừng coroutine tạo bóng mờ tàn ảnh
    public void StopDashEffect()
    {
        if (dashCoroutine != null) StopCoroutine(dashCoroutine);
    }

    // Kích hoạt coroutine tạo bóng mờ tàn ảnh
    public void StartDashEffect()
    {
        if (dashCoroutine != null) StopCoroutine(dashCoroutine);
        dashCoroutine = StartCoroutine(DashEffectCoroutine());
    }

    // Coroutine liên tục sinh ra bóng mờ tại vị trí của người chơi khi đang lướt
    private IEnumerator DashEffectCoroutine()
    {
        float delay = dashDelaySeconds > 0f ? dashDelaySeconds : 0.05f;
        while (true)
        {
            if (dashEffect != null)
            {
                // Khởi tạo bóng mờ tại vị trí hiện tại của nhân vật
                GameObject ghost = Instantiate(dashEffect, transform.position, transform.rotation);
                ghost.transform.localScale = transform.localScale;

                // Tắt Animator của bóng mờ để giữ nguyên tư thế tĩnh (freeze-frame) của player lúc lướt
                Animator ghostAnim = ghost.GetComponent<Animator>();
                if (ghostAnim == null) ghostAnim = ghost.GetComponentInChildren<Animator>();
                if (ghostAnim != null)
                {
                    ghostAnim.enabled = false;
                }

                // Lấy SpriteRenderer của Player và Bóng mờ
                SpriteRenderer playerSR = GetComponent<SpriteRenderer>();
                if (playerSR == null) playerSR = GetComponentInChildren<SpriteRenderer>();

                SpriteRenderer ghostSR = ghost.GetComponent<SpriteRenderer>();
                if (ghostSR == null) ghostSR = ghost.GetComponentInChildren<SpriteRenderer>();

                // Đồng bộ Sprite hình ảnh, hướng quay mặt (flipX) và Material tàn ảnh
                if (playerSR != null && ghostSR != null)
                {
                    ghostSR.sprite = playerSR.sprite;
                    ghostSR.flipX = playerSR.flipX;
                    if (ghostMaterial != null)
                    {
                        ghostSR.material = ghostMaterial;
                    }
                }

                // Thực hiện coroutine làm mờ dần và tự hủy đối tượng bóng mờ
                StartCoroutine(FadeGhostCoroutine(ghost, 0.35f));
            }

            yield return new WaitForSeconds(delay);
        }
    }


    // làm mờ bóng của player k phải là cái trắng tinh nữa và tự động hủy đối tượng
    private IEnumerator FadeGhostCoroutine(GameObject ghost, float duration)
    {
        SpriteRenderer sr = ghost.GetComponent<SpriteRenderer>();
        if (sr == null) sr = ghost.GetComponentInChildren<SpriteRenderer>();

        if (sr != null)
        {
            Color startColor = sr.color;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (ghost == null) yield break; // xóa dừng luôn
                elapsed += Time.deltaTime; // thời gian chạy
                //  làm mờ dần độ đục của bóng mờ 
                float alpha = Mathf.Lerp(0.5f, 0f, elapsed / duration);
                sr.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(duration);
        }

        // Tự động xóa bỏ đối tượng bóng mờ khỏi Scene để giải phóng bộ nhớ
        if (ghost != null)
        {
            Destroy(ghost);
        }
    }
}