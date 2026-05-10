using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    // tạm thời không dùng joystick
    // [Header("UI Components")] public Joystick Joystick;
    private PlayerInput playerInput;

    private void Awake()
    {
        // Lấy component Player và PlayerInput nằm trên cùng 1 GameObject
        // player = FindObjectOfType<Player>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void Update()
    {
        // JoyStickInput();
    }

    // Joy Stick di chuyển ngang ở trên màn hình
    // private void JoyStickInput()
    // {
    //     if (Joystick != null)
    //     {
    //         Vector2 joyInput = new Vector2(Joystick.Horizontal, Joystick.Vertical);
    //         // Nếu ngón tay đang kéo Joystick
    //         if (joyInput.magnitude > 0.1f)
    //         {
    //             player.moveInput = joyInput;
    //         }
    //         else
    //         {
    //             // Ưu tiên dùng joy 
    //             Vector2 keyboardInput = playerInput.actions["Move"].ReadValue<Vector2>();
    //             player.moveInput = keyboardInput;
    //         }
    //     }
    // }
    public void MoveRight()
    {
        Player.instance.moveInput = new Vector2(1f, 0f);
    }
    public void MoveLeft()
    {
        Player.instance.moveInput = new Vector2(-1f, 0f);
    }

    public void StopMove()
    {
        Player.instance.moveInput = Vector2.zero;
    }

    // Hàm này setup cái player input ở inspector
    public void OnMove(InputValue inputValue)
    {
        Player.instance.moveInput = inputValue.Get<Vector2>();
    }

    public void OnJump(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Player.instance.jumpPressed = true;
            Player.instance.jumpReleased = false;
        }
        else
        {
            Player.instance.jumpPressed = false;
            Player.instance.jumpReleased = true;
        }
    }

    public void OnAttack(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Player.instance.attackPressed = true;
        }
        else
        {
            Player.instance.attackPressed = false;
        }
    }

    public void OnKick(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Player.instance.kickPressed = true;
        }
        else
        {
            Player.instance.kickPressed = false;
        }
    }

    // Khi Click vào nút bấm trên màn hình
    public void ClickBtnAttack()
    {
        Player.instance.attackPressed = true;
    }

    public void ClickBtnJump()
    {
        Player.instance.jumpPressed = true;
        Player.instance.jumpReleased = false;
    }

    public void ClickBtnKick()
    {
        Player.instance.kickPressed = true;
    }
}