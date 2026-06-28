using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    // tạm thời không dùng joystick
    [Header("UI Components")] public Joystick Joystick;
    private PlayerInput playerInput;
    private Player player;
    private bool wasJoystickActive = false;
    private bool wasKeyboardActive = false;
    private bool isUIBtnMoving = false;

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
            if (Input.GetKeyDown(KeyCode.Q))
            {
                player.dashPressed = true;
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
            player.rangedPressed = false;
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
            Vector2 joyInput = new Vector2(Joystick.Horizontal, Joystick.Vertical);
            if (joyInput.magnitude > 0.1f)
            {
                player.moveInput = joyInput;
                wasJoystickActive = true;
                wasKeyboardActive = false;
                return;
            }
            else if (wasJoystickActive)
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
    // Dừng di chuyển
    public void StopMove()
    {
        if (player == null) AssignPlayer();
        if (player == null) return;
        isUIBtnMoving = false;
        player.moveInput = Vector2.zero;
    }

    // Hàm này setup cái player input ở inspector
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
        }
        else
        {
            player.attackPressed = false;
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
        }
        else
        {
            player.kickPressed = false;
        }
    }
// Bắn cung 
    public void OnRanged(InputValue inputValue)
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked())
        {
            player.rangedPressed = false;
            return;
        }

        if (inputValue.isPressed)
        {
            player.rangedPressed = true;
        }
        else
        {
            player.rangedPressed = false;
        }
    }

    // Khi Click vào nút bấm trên màn hình
    public void ClickBtnAttack()
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked()) return;
        player.attackPressed = true;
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
    }
// Nút bấm lướt trên màn hình
    public void ClickBtnDash()
    {
        if (player == null) AssignPlayer();
        if (player == null) return;

        if (IsInputBlocked()) return;
        player.dashPressed = true;
    }
}