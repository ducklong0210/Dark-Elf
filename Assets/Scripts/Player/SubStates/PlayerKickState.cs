using UnityEngine;

public class PlayerKickState : PlayerState
{
    public PlayerKickState(Player player) : base(player)
    {
    }

    public override void Enter()
    {
        KickPressed = false;
        if (player != null)
        {
            // KickPressed = true;
            anim.SetTrigger("isKicking");
        }
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        if (KickPressed)
        {
            stateMachine.ChangeState(player.kickState);
            return;
        }
        if (AttackPressed)
        {
            stateMachine.ChangeState(player.attackState);
            return;
        }
       
        if (Mathf.Abs(player.moveInput.x) > 0.1f)
        {
            stateMachine.ChangeState(player.runState);
        }
        else
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void Exit()
    {
        base.Exit();
    }
}