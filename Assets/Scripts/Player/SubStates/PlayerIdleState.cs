using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        core.Movement.SetVelocityX(0f);
        anim.SetBool("isIdle", true);
        // rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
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
                return;
            }
        }

        if (AttackPressed )
        {
            AttackPressed = false;
            stateMachine.ChangeState(player.attackState);
            return;
        }

        if (KickPressed )
        {
            KickPressed = false;
            stateMachine.ChangeState(player.kickState);
            return;
        }

        if (JumpPressed && core.CollisionSenses.Ground)
        {
            JumpPressed = false;
            stateMachine.ChangeState(player.jumpState);
            return;
        }

        if (Mathf.Abs(player.moveInput.x) > 0.1f )
        {
            stateMachine.ChangeState(player.runState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        if (core.CollisionSenses.Ground)
        {
            core.Movement.SetVelocityX(0f);
        }
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool("isIdle", false);
    }
}