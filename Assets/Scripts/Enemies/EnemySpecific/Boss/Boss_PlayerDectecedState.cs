using UnityEngine;

public class Boss_PlayerDectecedState : PlayerDetectedState
{
    private Boss boss;

    public Boss_PlayerDectecedState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_PlayerDetectedState stateData, Boss boss) : base(enemy, enemyStateMachine, animBoolName,
        stateData)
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
        }
        else if (performLongRangeAction)
        {
            if (Time.time >= boss.meleeAttackState.lastTimeAttack +
                boss.meleeAttackState.attackCoolDown)
            {
                enemyStateMachine.ChangeState(boss.rangedAttackState);
            }
        }
        else if (!isPlayerInMaxAgroRange)
        {
            enemyStateMachine.ChangeState(boss.lookForPlayerState);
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
