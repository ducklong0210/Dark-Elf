using UnityEngine;

public class Boss_RangedAttackState : RangedAttackState
{
    private Boss boss;

    public Boss_RangedAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        Transform attackPosition, D_RangedAttackState stateData, Boss boss)
        : base(enemy, enemyStateMachine, animBoolName, attackPosition, stateData)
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

        if (isAnimationFinished)
        {
            if (isPlayerIsMinAgroRange)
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
