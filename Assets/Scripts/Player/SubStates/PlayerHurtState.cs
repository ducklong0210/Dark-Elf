using UnityEngine;

public class PlayerHurtState : PlayerState
{
    public PlayerHurtState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

    public override void Enter()
    {
        base.Enter();
        isAbilityDone = false;
        anim.SetTrigger("isHurt");
        core.Movement.SetVelocityX(0f);
        player.audioManager.PlaySFX(player.audioManager.playerHurtClip);
    }

    public override void Update()
    {
        base.Update();

        if (isAbilityDone)
        {
            stateMachine.ChangeState(player.idleState);
        }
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
    }

    public override void Exit()
    {
        base.Exit();
        // anim.SetBool("isHurt", false);
        stateMachine.ChangeState(player.idleState);
    }
}


