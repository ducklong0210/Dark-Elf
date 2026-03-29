using System;
using UnityEngine;
using UnityEngine.InputSystem;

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

    [Header("Components")] public Joystick Joystick;
    public Rigidbody2D rb { get; private set; }
    public PlayerInput playerInput { get; private set; }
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

    // [Header("GroundCheck")] public Transform groundCheck;
    // public float groundCheckRadius; // Bán kính vùng kiểm tra
    // public LayerMask groundLayer; // Layer của mặt đất
    // public bool isGrounded; // kiểm tra có đứng trên mặt đất hay không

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
        playerInput = GetComponent<PlayerInput>();
        MovementCollider = GetComponent<BoxCollider2D>();
        
        core = GetComponentInChildren<Core>();
        stateMachine = new PlayerStateMachine();

        // Khởi tạo các state
        idleState = new PlayerIdleState(this);
        jumpState = new PlayerJumpState(this);
        runState = new PlayerRunState(this);
        attackState = new PlayerAttackState(this, GetComponentInChildren<Weapon>(true));
        kickState = new PlayerKickState(this);
        hurtState = new PlayerHurtState(this);
        deathState = new PlayerDeathState(this);
    }

    // Thiết lập trạng thái ban đầu cho player
    void Start()
    {
       
        stateMachine.Initialize(idleState);
    }

    void Update()
    {
        core.LogicUpdate();
        stateMachine.CurrentState.Update();
        HandleAnimation();
        JoyStickInput();
    }

    void FixedUpdate()
    {
        //xử lý vật lý của trạng thái hiện tại
        stateMachine.CurrentState.FixedUpdate();
    }

    // Joy Stick di chuyển ngang ở trên màn hình
    private void JoyStickInput()
    {
        if (Joystick != null)
        {
            Vector2 joyInput = new Vector2(Joystick.Horizontal, Joystick.Vertical);
            // Nếu ngón tay đang kéo Joystick
            if (joyInput.magnitude > 0.1f)
            {
                moveInput = joyInput;
            }
            else
            {
                // Ưu tiên dùng joy 
                Vector2 keyboardInput = playerInput.actions["Move"].ReadValue<Vector2>();

                //đứng yên nếu k dùng gì
                if (keyboardInput.magnitude == 0)
                {
                    moveInput = Vector2.zero;
                }
            }
        }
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

    // void CheckGrounded()
    // {
    //     isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    // }

    // Hàm này setup cái player input ở inspector
    public void OnMove(InputValue inputValue)
    {
        moveInput = inputValue.Get<Vector2>();
    }

    public void OnJump(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            jumpPressed = true;
            jumpReleased = false;
            Debug.Log("Đã nhận nút nhảy!");
        }
        else
        {
            jumpPressed = false;
            jumpReleased = true;
        }
    }

    public void OnAttack(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            attackPressed = true;
            Debug.Log("Đã nhận nút tấn công!");
        }
        else
        {
            attackPressed = false;
        }
    }

    public void OnKick(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            kickPressed = true;
            Debug.Log("Đã nhận nút đá!");
        }
        else
        {
            kickPressed = false;
        }
    }


    // Khi Click vào nút bấm trên màn hình
    public void ClickBtnAttack()
    {
        attackPressed = true;
    }

    public void ClickBtnJump()
    {
        jumpPressed = true;
        jumpReleased = false;
    }

    public void ClickBtnKick()
    {
        kickPressed = true;
    }


    // Vẽ vòng tròn xung quanh groundCheck để check nhân vật chạm đất
    // private void OnDrawGizmosSelected()
    // {
    //     Gizmos.color = Color.red;
    //     Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    // }
}