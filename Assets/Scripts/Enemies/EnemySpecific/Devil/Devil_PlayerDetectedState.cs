using UnityEngine;

public class Devil_PlayerDectectedState : PlayerDetectedState
{
    private Devil devil;

    public Devil_PlayerDectectedState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_PlayerDetectedState stateData, Devil devil) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
            return;
        }
        else if (performLongRangeAction)
        {
            enemyStateMachine.ChangeState(devil.chargeState);
        }
        else if (!isPlayerInMaxAgroRange)
        {
            enemyStateMachine.ChangeState(devil.lookForPlayerState);
        }
        else if (!isDetectingLedge)
        {
            core.Movement.Flip();
            enemyStateMachine.ChangeState(devil.enemyIdleState);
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
