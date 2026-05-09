using UnityEngine;

public class Succubus_ChargeState : ChargeState
{
    private Succubus succubus;

    public Succubus_ChargeState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_ChargeState stateData, Succubus succubus) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.succubus = succubus;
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
            if (Time.time >= succubus.meleeAttackState.lastTimeAttack + succubus.meleeAttackState.attackCoolDown)
            {
                enemyStateMachine.ChangeState(succubus.meleeAttackState);
            }
            else
            {
                // chưa đủ thời gian sẽ chuyển vào cái này
                enemyStateMachine.ChangeState(succubus.playerDetectedState);
            }
        }
        else if (!isDetectingLedge && isDetectingWall)
        {
            enemyStateMachine.ChangeState(succubus.lookForPlayerState);
        }
        else if (isChargeTimeOver)
        {
            if (isPlayerInMinAgroRange)
            {
                enemyStateMachine.ChangeState(succubus.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(succubus.lookForPlayerState);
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