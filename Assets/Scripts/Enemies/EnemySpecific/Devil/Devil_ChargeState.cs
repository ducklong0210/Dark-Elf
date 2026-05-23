using UnityEngine;

public class Devil_ChargeState : ChargeState
{
    private Devil devil;

    public Devil_ChargeState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_ChargeState stateData, Devil devil) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.devil = devil;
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
            if (Time.time >= devil.meleeAttackState.lastTimeAttack + devil.meleeAttackState.attackCoolDown)
            {
                enemyStateMachine.ChangeState(devil.meleeAttackState);
            }
            else
            {
                // chưa đủ thời gian sẽ chuyển vào cái này
                enemyStateMachine.ChangeState(devil.playerDetectedState);
            }
        }
        else if (!isDetectingLedge && isDetectingWall)
        {
            enemyStateMachine.ChangeState(devil.lookForPlayerState);
        }
        else if (isChargeTimeOver)
        {
            if (isPlayerInMinAgroRange)
            {
                enemyStateMachine.ChangeState(devil.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(devil.lookForPlayerState);
            }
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
