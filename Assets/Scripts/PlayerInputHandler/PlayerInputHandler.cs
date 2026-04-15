using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [Header("UI Components")]
    public Joystick Joystick;
    private Player player;
    private PlayerInput playerInput;

    private void Awake()
    {
        // Lấy component Player và PlayerInput nằm trên cùng 1 GameObject
        player = GetComponent<Player>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void Update()
    {
        JoyStickInput();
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
                player.moveInput = joyInput;
            }
            else
            {
                // Ưu tiên dùng joy 
                Vector2 keyboardInput = playerInput.actions["Move"].ReadValue<Vector2>();
                player.moveInput = keyboardInput;
            }
        }
    }
    
    // Hàm này setup cái player input ở inspector
    public void OnMove(InputValue inputValue)
    {
        player.moveInput = inputValue.Get<Vector2>();
    }

    public void OnJump(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            player.jumpPressed = true;
            player.jumpReleased = false;
            Debug.Log("Đã nhận nút nhảy!");
        }
        else
        {
            player.jumpPressed = false;
            player.jumpReleased = true;
        }
    }

    public void OnAttack(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            player.attackPressed = true;
            Debug.Log("Đã nhận nút tấn công!");
        }
        else
        {
            player.attackPressed = false;
        }
    }

    public void OnKick(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            player.kickPressed = true;
            Debug.Log("Đã nhận nút đá!");
        }
        else
        {
            player.kickPressed = false;
        }
    }
    
    // Khi Click vào nút bấm trên màn hình
    public void ClickBtnAttack()
    {
        player.attackPressed = true;
    }
    
    public void ClickBtnJump()
    {
        player.jumpPressed = true;
        player.jumpReleased = false;
    }
    
    public void ClickBtnKick()
    {
        player.kickPressed = true;
    }
}
