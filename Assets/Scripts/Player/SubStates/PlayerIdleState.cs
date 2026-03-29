using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player player) : base(player) { }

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

        // if (player.attackPressed)
        // {
        //     stateMachine.ChangeState(player.attackState);
        //     player.attackPressed = false;
        //     return;
        // }
        //
        // if (player.kickPressed)
        // {
        //     stateMachine.ChangeState(player.kickState);
        //     player.kickPressed = false;
        //     return;
        // }

        if (JumpPressed && core.CollisionSenses.Ground)
        {
            JumpPressed = false;
            stateMachine.ChangeState(player.jumpState);
            return;
        }

        if (Mathf.Abs(player.moveInput.x) > 0.1f)
        {
            stateMachine.ChangeState(player.runState);
        }
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
        // if (player.isGrounded)
        // {
        //     rb.linearVelocity = Vector2.zero; 
        // }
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