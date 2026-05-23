using UnityEngine;

public class DemonArcher2_ChargeState : ChargeState
{
    private DemonArcher2 demonArcher2;

    public DemonArcher2_ChargeState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_ChargeState stateData, DemonArcher2 demonArcher2) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.demonArcher2 = demonArcher2;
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
            if (Time.time >= demonArcher2.meleeAttackState.lastTimeAttack +
                demonArcher2.meleeAttackState.attackCoolDown)
            {
                enemyStateMachine.ChangeState(demonArcher2.meleeAttackState);
            }
            else
            {
                // chưa đủ thời gian sẽ chuyển vào cái này
                enemyStateMachine.ChangeState(demonArcher2.playerDetectedState);
            }
        }
        else if (!isDetectingLedge && isDetectingWall)
        {
            enemyStateMachine.ChangeState(demonArcher2.lookForPlayerState);
        }
        else if (isChargeTimeOver)
        {
            if (isPlayerInMinAgroRange)
            {
                enemyStateMachine.ChangeState(demonArcher2.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(demonArcher2.lookForPlayerState);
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