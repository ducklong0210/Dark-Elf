using UnityEngine;

public class HellKnight_PlayerDetectedState : PlayerDetectedState
{
    private HellKnight hellKnight;

    public HellKnight_PlayerDetectedState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_PlayerDetectedState stateData, HellKnight hellKnight) : base(enemy, enemyStateMachine, animBoolName,
        stateData)
    {
        this.hellKnight = hellKnight;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        if (performCloseRangeAction)
        {
            if (Time.time >= hellKnight.meleeAttackState.lastTimeAttack + hellKnight.meleeAttackState.attackCoolDown)
            {
                enemyStateMachine.ChangeState(hellKnight.meleeAttackState);
            }

            return;
        }
        else if (performLongRangeAction)
        {
            enemyStateMachine.ChangeState(hellKnight.chargeState);
        }
        else if (!isPlayerInMaxAgroRange)
        {
            enemyStateMachine.ChangeState(hellKnight.lookForPlayerState);
        }
        else if (!isDetectingLedge)
        {
            core.Movement.Flip();
            enemyStateMachine.ChangeState(hellKnight.enemyIdleState);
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