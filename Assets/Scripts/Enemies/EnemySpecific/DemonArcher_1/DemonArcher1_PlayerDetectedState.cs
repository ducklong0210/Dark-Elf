using UnityEngine;

public class DemonArcher1_PlayerDetectedState : PlayerDetectedState
{
    private DemonArcher1 demonArcher1;

    public DemonArcher1_PlayerDetectedState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_PlayerDetectedState stateData, DemonArcher1 demonArcher1) : base(enemy, enemyStateMachine, animBoolName,
        stateData)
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
        }
        else if (performLongRangeAction)
        {
            if (Time.time >= demonArcher1.meleeAttackState.lastTimeAttack +
                demonArcher1.meleeAttackState.attackCoolDown)
            {
                enemyStateMachine.ChangeState(demonArcher1.rangedAttackState);
            }
        }
        else if (!isPlayerInMaxAgroRange)
        {
            enemyStateMachine.ChangeState(demonArcher1.lookForPlayerState);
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