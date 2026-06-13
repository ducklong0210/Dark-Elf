using UnityEngine;

public class PlayerRunState : PlayerState
{
    public PlayerRunState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        anim.SetBool("isRunning", true);
        if (player.audioManager != null)
        {
            player.audioManager.StartRunPlayer();
        }
    }

    public override void Update()
    {
        base.Update();

        if (DashPressed)
        {
            DashPressed = false;
            if (Time.time >= player.lastDashTime + player.dashCooldown)
            {
                stateMachine.ChangeState(player.dashState);
                if (player.audioManager != null)
                {
                    player.audioManager.StopRunPlayer();
                }
                return;
            }
        }

        int xInput = Mathf.RoundToInt(player.moveInput.x);
        core.Movement.CheckIfShouldFlip(xInput);
        if (AttackPressed)
        {
            AttackPressed = false;
            stateMachine.ChangeState(player.attackState);
            return;
        }

        if (KickPressed)
        {
            KickPressed = false;
            stateMachine.ChangeState(player.kickState);
            return;
        }

        if (JumpPressed && core.CollisionSenses.Ground)
        {
            stateMachine.ChangeState(player.jumpState);
            if (player.audioManager != null)
            {
                player.audioManager.StopRunPlayer();
            }
            return;
        }

        if (Mathf.Abs(player.moveInput.x) < 0.1f)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        float speed = Mathf.Abs(player.moveInput.x) * player.runSpeed;
        core.Movement.SetVelocityX(speed * core.Movement.FacingDirection);
    }

    public override void Exit()
    {
        base.Exit();
        if (player.audioManager != null)
        {
            player.audioManager.StopRunPlayer();
        }
        anim.SetBool("isRunning", false);
    }
}