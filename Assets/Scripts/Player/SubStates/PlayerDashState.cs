using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerState
{
    public float dashSpeed = 20f; // Tốc độ di chuyển khi lướt
    public float dashDuration = 0.2f; // Thời gian duy trì cú lướt

    private float _dashTime; // Thời gian còn lại của cú lướt
    private int dashDirection; // Hướng di chuyển khi lướt

    private float originalGravity; // Trọng lực ban đầu của nhân vật

    public PlayerDashState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        isAbilityDone = false;
        _dashTime = dashDuration;
        dashDirection = core.Movement.FacingDirection;
        player.lastDashTime = Time.time;

        // Tắt trọng lực tạm thời để lướt ngang mượt mà, không bị rơi tự do
        if (player.rb != null)
        {
            originalGravity = player.rb.gravityScale;
            player.rb.gravityScale = 0f;
        }

        // Reset inputs to tránh lưu đệm hành động tự động sau khi kết thúc lướt
        player.attackPressed = false;
        player.kickPressed = false;
        player.jumpPressed = false;

        // Kích hoạt tạo bóng mờ tàn ảnh
        player.StartDashEffect();
    }

    public override void Exit()
    {
        base.Exit();
        // Dừng hiệu ứng tạo bóng mờ tàn ảnh
        player.StopDashEffect();

        // Khôi phục lại trọng lực bình thường cho nhân vật
        if (player.rb != null)
        {
            player.rb.gravityScale = originalGravity;
        }
    }

    public override void Update()
    {
        base.Update();

        _dashTime -= Time.deltaTime; // Giảm thời gian còn lại của cú lướt

        if (_dashTime <= 0f) // Nếu thời gian còn lại của cú lướt nhỏ hơn 0
        {
            isAbilityDone = true; // Kết thúc cú lướt
        }

        if (isAbilityDone)
        {
            if (Mathf.Abs(player.moveInput.x) > 0.1f)
            {
                stateMachine.ChangeState(player.runState);
            }
            else
            {
                stateMachine.ChangeState(player.idleState);
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        core.Movement.SetVelocityX(dashSpeed * dashDirection);
        core.Movement.SetVelocityY(0f);
    }
}