using UnityEngine;

public class DemonArcher2_PlayerDetectedState : PlayerDetectedState
{
    private DemonArcher2 demonArcher2;

    public DemonArcher2_PlayerDetectedState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_PlayerDetectedState stateData, DemonArcher2 demonArcher2) : base(enemy, enemyStateMachine, animBoolName,
        stateData)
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
        }
        else if (performLongRangeAction)
        {
            if (Time.time >= demonArcher2.meleeAttackState.lastTimeAttack +
                demonArcher2.meleeAttackState.attackCoolDown)
            {
                enemyStateMachine.ChangeState(demonArcher2.rangedAttackState);
            }
        }
        else if (!isPlayerInMaxAgroRange)
        {
            enemyStateMachine.ChangeState(demonArcher2.lookForPlayerState);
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