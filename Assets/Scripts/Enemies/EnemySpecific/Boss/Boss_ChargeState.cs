using UnityEngine;

public class Boss_ChargeState : ChargeState
{
    private Boss boss;

    public Boss_ChargeState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_ChargeState stateData, Boss boss) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.boss = boss;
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
            if (Time.time >= boss.meleeAttackState.lastTimeAttack +
                boss.meleeAttackState.attackCoolDown)
            {
                enemyStateMachine.ChangeState(boss.meleeAttackState);
            }
            else
            {
                // chưa đủ thời gian sẽ chuyển vào cái này
                enemyStateMachine.ChangeState(boss.playerDetectedState);
            }
        }
        else if (!isDetectingLedge && isDetectingWall)
        {
            enemyStateMachine.ChangeState(boss.lookForPlayerState);
        }
        else if (isChargeTimeOver)
        {
            if (isPlayerInMinAgroRange)
            {
                enemyStateMachine.ChangeState(boss.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(boss.lookForPlayerState);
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
