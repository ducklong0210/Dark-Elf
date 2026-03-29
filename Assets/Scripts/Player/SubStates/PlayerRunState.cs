using UnityEngine;

public class PlayerRunState : PlayerState
{
    public PlayerRunState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        base.Enter();
        anim.SetBool("isRunning", true);
    }

    public override void Update()
    {
        base.Update();
        
        int xInput = Mathf.RoundToInt(player.moveInput.x);
        core.Movement.CheckIfShouldFlip(xInput);
        if (AttackPressed)
        {
            stateMachine.ChangeState(player.attackState);
            // player.attackPressed = false;
            return;
        }
        
        if (KickPressed)
        {
            stateMachine.ChangeState(player.kickState);
            // player.kickPressed = false;
            return;
        }
        if (JumpPressed && core.CollisionSenses.Ground)
        {
            stateMachine.ChangeState(player.jumpState);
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
        anim.SetBool("isRunning", false);
    }

}