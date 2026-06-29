using UnityEngine;

public class PlayerKickState : PlayerState
{
    public PlayerKickState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine)
    {
    }


    public override void Enter()
    {
        base.Enter();
        KickPressed = false;
        isAbilityDone = false;
        anim.SetBool("isKicking", true);
        if (player.weapon != null)
        {
            player.weapon.EnterWeapon();
        }
    }

    public override void Update()
    {
        base.Update();

        if (!isAbilityDone) return;

        if (CheckJump())
        {
            return;
        }

        if (DashPressed && Time.time >= player.lastDashTime + player.dashCooldown)
        {
            DashPressed = false;
            stateMachine.ChangeState(player.dashState);
            return;
        }

        if (KickPressed)
        {
            KickPressed = false;
            stateMachine.ChangeState(player.kickState);
            return;
        }

        if (AttackPressed)
        {
            AttackPressed = false;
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
        core.Movement.SetVelocityX(0f);
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool("isKicking", false);
        if (player.weapon != null)
        {
            player.weapon.ExitWeapon();
        }
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }
}