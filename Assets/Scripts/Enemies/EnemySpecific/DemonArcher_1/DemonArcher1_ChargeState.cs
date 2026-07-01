using UnityEngine;

public class DemonArcher1_ChargeState : ChargeState
{
    private DemonArcher1 demonArcher1;

    public DemonArcher1_ChargeState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_ChargeState stateData, DemonArcher1 demonArcher1) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.demonArcher1 = demonArcher1;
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
            if (Time.time >= demonArcher1.meleeAttackState.lastTimeAttack +
                demonArcher1.meleeAttackState.attackCoolDown)
            {
                enemyStateMachine.ChangeState(demonArcher1.meleeAttackState);
            }
            else
            {
                // chưa đủ thời gian sẽ chuyển vào cái này
                enemyStateMachine.ChangeState(demonArcher1.playerDetectedState);
            }
        }
        else if (!isDetectingLedge || isDetectingWall)
        {
            enemyStateMachine.ChangeState(demonArcher1.lookForPlayerState);
        }
        else if (isChargeTimeOver)
        {
            if (isPlayerInMinAgroRange)
            {
                enemyStateMachine.ChangeState(demonArcher1.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(demonArcher1.lookForPlayerState);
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