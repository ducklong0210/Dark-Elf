using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [Header("UI Components")] public Joystick Joystick;
    private PlayerInput playerInput;
    private Player player;
    private bool wasJoystickActive = false; // để check khi không dùng joystick
    private bool wasKeyboardActive = false; // để check khi không dùng keyboard
    private bool isUIBtnMoving = false; // để check khi dùng joystick
    private static float attackPressTime; // thời gian nhấn attack
    private static float kickPressTime; // thời gian nhấn kick
    private static float dashPressTime; // thời gian nhấn dash
    private const float inputBufferTime = 0.3f; // bộ nhớ đệm cho input

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        AssignPlayer();
    }

    // Gán player nếu chưa có
    private void AssignPlayer()
    {
        if (Player.instance != null)
        {
            player = Player.instance;
        }
        else
        {
            player = FindObjectOfType<Player>();
        }
    }

    // Update là nơi nhận input từ bàn phím và joystick
    private void Update()
    {
        if (player == null)
        {
            AssignPlayer();
            if (player == null) return;
        }

        if (playerInput == null)
        {
            playerInput = GetComponent<PlayerInput>();
            if (playerInput == null && player != null)
            {
                playerInput = player.GetComponent<PlayerInput>();
            }
        }

        JoyStickInput();

        if (player != null && !IsInputBlocked())
        {
            // Xóa các đầu vào đã hết hạn trong bộ nhớ đệm
            if (player.attackPressed && Time.time - attackPressTime > inputBufferTime)
            {
                player.attackPressed = false;
            }

            if (player.kickPressed && Time.time - kickPressTime > inputBufferTime)
            {
                player.kickPressed = false;
            }
        }

        if (IsInputBlocked())
        {
            player.moveInput = Vector2.zero;
            player.runPressed = false;
            player.jumpPressed = false;
            player.jumpReleased = true;
            player.attackPressed = false;
            player.kickPressed = false;
            player.dashPressed = false;
        }
    }

    // Kiểm tra xem có bị chặn input không
    private bool IsInputBlocked()
    {
        if (TutorialManager.instance != null &&
            TutorialManager.instance.tutorialPanel != null &&
            TutorialManager.instance.tutorialPanel.activeSelf)
        {
            return true;
        }
        // khi mà chuyển map nó sẽ block các nút 
        if (LevelManager.instance != null &&
            LevelManager.instance.fadeCanvasGroup != null &&
            LevelManager.instance.fadeCanvasGroup.gameObject.activeSelf)
        {
            return true;
        }

        return false;
    }

    // Joy Stick di chuyển ngang ở trên màn hình
    private void JoyStickInput()
    {
        if (player == null) return;
        if (isUIBtnMoving) return; // Ưu tiên nút bấm UI di chuyển, không ghi đè

        // 1. Kiểm tra Joystick
        if (Joystick != null)
        {
            // dùng joystick 
            Vector2 joyInput = new Vector2(Joystick.Horizontal, 0f); // chỉ di chuyển ngang
            if (joyInput.magnitude > 0.1f) // nếu giá trị tuyệt đối lớn hơn 0.1f thì 
            {
                // gán moveInput của player bằng joystickInput
                player.moveInput = joyInput;
                wasJoystickActive = true; // set đã dùng joystick
                wasKeyboardActive = false; // reset không dùng keyboard
                return;
            }
            else if (wasJoystickActive) // nếu đang dùng joystick thì reset lại moveinput
            {
                player.moveInput = Vector2.zero;
                wasJoystickActive = false;
                return;
            }
        }

        // 2. Kiểm tra bàn phím nếu không dùng Joystick hoặc Joystick đang ở tâm
        if (playerInput != null && playerInput.actions != null)
        {   
            var moveAction = playerInput.actions.FindAction("Move");
            if (moveAction != null)
            {
                // đọc giá trị moveInput từ bàn phím
                Vector2 keyboardInput = moveAction.ReadValue<Vector2>();
                if (keyboardInput.magnitude > 0.1f)
                {
                    player.moveInput = keyboardInput;
                    wasKeyboardActive = true;
                }
                else if (wasKeyboardActive)
                {
                    player.moveInput = Vector2.zero;
                    wasKeyboardActive = false;
                }
            }
        }
    }

    // Hàm này setup cái player input ở inspector nhận di chuyển từ người chơi
    public void OnMove(InputValue inputValue)
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked())
        {
            player.moveInput = Vector2.zero;
            return;
        }

        player.moveInput = inputValue.Get<Vector2>();
    }

// Nhảy
    public void OnJump(InputValue inputValue)
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked())
        {
            player.jumpPressed = false;
            player.jumpReleased = true;
            return;
        }

        if (inputValue.isPressed)
        {
            player.jumpPressed = true;
            player.jumpReleased = false;
        }
        else
        {
            player.jumpPressed = false;
            player.jumpReleased = true;
        }
    }

// Đấm
    public void OnAttack(InputValue inputValue)
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked())
        {
            player.attackPressed = false;
            return;
        }

        if (inputValue.isPressed)
        {
            player.attackPressed = true;
            attackPressTime = Time.time;
        }
    }

// Đá
    public void OnKick(InputValue inputValue)
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked())
        {
            player.kickPressed = false;
            return;
        }

        if (inputValue.isPressed)
        {
            player.kickPressed = true;
            kickPressTime = Time.time;
        }
    }

    public void OnDash(InputValue inputValue)
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked())
        {
            player.dashPressed = false;
            return;
        }

        if (inputValue.isPressed)
        {
            player.dashPressed = true;
            dashPressTime = Time.time;
        }
    }

    // Khi Click vào nút bấm trên màn hình
    public void ClickBtnAttack()
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked()) return;
        player.attackPressed = true;
        attackPressTime = Time.time;
    }

// Nút bấm nhảy trên màn hình
    public void ClickBtnJump()
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked()) return;
        player.jumpPressed = true;
        player.jumpReleased = false;
    }

// Nút bấm đá trên màn hình
    public void ClickBtnKick()
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked()) return;
        player.kickPressed = true;
        kickPressTime = Time.time;
    }

// Nút bấm lướt trên màn hình
    public void ClickBtnDash()
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked()) return;
        player.dashPressed = true;
        dashPressTime = Time.time;
    }
}