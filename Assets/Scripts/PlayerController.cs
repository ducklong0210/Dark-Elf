using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float runSpeed = 10f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded;
    public Joystick Joystick;
    private static PlayerController instance;

    private PlayerHealth playerHealth;

    public static PlayerController gI()
    {
        return instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        playerHealth = GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        HandleMove();
        HanldeJump();
        UpdateAnimation();
        AttackAndKickPC();
        // Demo 
        Demo1();
    }

    public void JumpMobile()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    public void PlayerAttack()
    {
        if (playerHealth.currentHealthHP > 0)
        {
            animator.SetTrigger("isAttacking");
        }
    }

    public void PlayerKicking()
    {
        if (playerHealth.currentHealthHP > 0)
        {
            animator.SetTrigger("isKicking");
        }
    }

    private void HandleMove()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        // kểm tra joy stick có được sử dụng không
        if (Joystick != null && Mathf.Abs(Joystick.Horizontal) > 0.1f)
        {
            moveInput = Joystick.Horizontal;
        }

        rb.linearVelocity = new Vector2(runSpeed * moveInput, rb.linearVelocity.y);
        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    private void HanldeJump()
    {
        if ((Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void UpdateAnimation()
    {
        bool isRunning = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        bool isJumping = !isGrounded && rb.linearVelocity.y > 0.1f;
        bool isFallingDown = !isGrounded && rb.linearVelocity.y < -0.1f;
        animator.SetFloat("JumpDown", rb.linearVelocity.y);
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isJumping", isJumping);
        animator.SetBool("isFllaingDown", isFallingDown);
        animator.SetBool("isRunning", isRunning);
    }

    private void AttackAndKickPC()
    {
        if (Input.GetKey(KeyCode.Alpha1))
        {
            animator.SetTrigger("isAttacking");
        }

        if (Input.GetKey(KeyCode.Alpha2))
        {
            animator.SetTrigger("isKicking");
        }
    }

    private void Demo1()
    {
        int a = 1;
        int b = 9;
        if (Input.GetKey(KeyCode.F))
        {
            Debug.Log("a+b = thay đổi" + (a + b));
        }
    }
}