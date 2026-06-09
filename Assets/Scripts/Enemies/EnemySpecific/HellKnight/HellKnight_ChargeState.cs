using UnityEngine;

public class HellKnight_ChargeState : ChargeState
{
    private HellKnight hellKnight;

    public HellKnight_ChargeState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_ChargeState stateData, HellKnight hellKnight) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
            else
            {
                // chưa đủ thời gian sẽ chuyển vào cái này
                enemyStateMachine.ChangeState(hellKnight.playerDetectedState);
            }
        }
        else if (!isDetectingLedge && isDetectingWall)
        {
            enemyStateMachine.ChangeState(hellKnight.lookForPlayerState);
        }
        else if (isChargeTimeOver)
        {
            if (isPlayerInMinAgroRange)
            {
                enemyStateMachine.ChangeState(hellKnight.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(hellKnight.lookForPlayerState);
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}
