using UnityEngine;

public class Boss_MeleeAttackState : MeleeAttackState
{
    private Boss boss;

    public Boss_MeleeAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        Transform attackPosition, D_MeleeAttackState stateData, Boss boss)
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
            if (Time.time < lastTimeAttack + attackCoolDown)
            {
                enemyStateMachine.ChangeState(boss.playerDetectedState);
                return;
            }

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
