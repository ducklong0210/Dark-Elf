using System;
using UnityEngine;

public class PlayerJumpState : PlayerState
{
    // tránh ấn liên tục nhảy 2 lần   
    private float groundCheckDelay = 0.1f;
    private float groundCheckTimer;

    public PlayerJumpState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {
    }


    public override void Enter()
    {
        base.Enter();
        groundCheckTimer = groundCheckDelay;
        anim.SetBool("isJumping", true);
        core.Movement.SetVelocityY(player.jumpForce);
        JumpPressed = false;
        JumpReleased = false;
        if (player.audioManager != null)
        {
            player.audioManager.PlaySFX(player.audioManager.playerJumpClip);
        }
    }

    public override void Update()
    {
        base.Update();
        player.ApplyVariableGravity();
        
        int xInput = Mathf.RoundToInt(player.moveInput.x);
        core.Movement.CheckIfShouldFlip(xInput);

        if (groundCheckTimer > 0f)
        {
            groundCheckTimer -= Time.deltaTime;
        }
        else
        {
            if (core.CollisionSenses.Ground || core.Movement.CurrentVelocity.y < 0.1f)
            {
                stateMachine.ChangeState(player.idleState);
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (JumpReleased && core.Movement.CurrentVelocity.y > 0.1f)
        {
            core.Movement.SetVelocityY(core.Movement.CurrentVelocity.y * player.jumpCutMultiplier);
            JumpReleased = false;
        }

        float speed = Mathf.Abs(player.moveInput.x) * player.runSpeed;
        core.Movement.SetVelocityX(speed * core.Movement.FacingDirection);
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool("isJumping", false);
    }
}