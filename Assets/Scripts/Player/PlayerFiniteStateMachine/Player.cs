using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("State Machine")]
    // Các trạng thái của nhân vật trong FSM
    public PlayerStateMachine stateMachine;
    public PlayerIdleState idleState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerRunState runState { get; private set; }
    public PlayerAttackState attackState { get; private set; }
    public PlayerKickState kickState { get; private set; }
    public PlayerHurtState hurtState { get; private set; }
    public PlayerDeathState deathState { get; private set; }

    [Header("Components")] 
    public Rigidbody2D rb { get; private set; }
    public CapsuleCollider2D playerCollider { get; private set; }
    public Animator anim { get; private set; }
    public Core core { get; private set; }
    public BoxCollider2D MovementCollider { get; private set; }
    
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

    // Khởi tạo các component
    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<CapsuleCollider2D>();
        MovementCollider = GetComponent<BoxCollider2D>();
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

        // Subscribe event từ Combat — khi bị dame sẽ tự động chuyển sang HurtState
        if (core.Combat != null)
        {
            core.Combat.OnDamaged += OnTakeDamage;
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe tránh memory leak
        if (core.Combat != null)
        {
            core.Combat.OnDamaged -= OnTakeDamage;
        }
    }

    // Được gọi tự động bởi Combat.OnDamaged event
    private void OnTakeDamage(float damage)
    {
        if (PlayerHealth.gI() == null) return;
        PlayerHealth.gI().AttackPlayer(damage);
        if (PlayerHealth.gI().currentHealthHP > 0)
        {
            stateMachine.ChangeState(hurtState);
        }
        else
        {
            stateMachine.ChangeState(deathState);
        }
    }

    private void Update()
    {
        core.LogicUpdate();
        stateMachine.CurrentState.Update();
        HandleAnimation();
    }

    void FixedUpdate()
    {
        //xử lý vật lý của trạng thái hiện tại
        stateMachine.CurrentState.FixedUpdate();
    }

    private void HandleAnimation()
    {
        anim.SetBool("isGrounded", core.CollisionSenses.Ground);
        anim.SetFloat("yVelocity", core.Movement.CurrentVelocity.y);
    }

    public void ApplyVariableGravity()
    {
        if (rb.linearVelocity.y < -0.1f)
        {
            rb.gravityScale = fallGravity;
        }
        else if (rb.linearVelocity.y > 0.1f)
        {
            rb.gravityScale = jumpGravity;
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
    }
}