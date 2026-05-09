using UnityEngine;

public class DemonArcher1_MeleeAttackState : MeleeAttackState
{
    private DemonArcher1 demonArcher1;

    public DemonArcher1_MeleeAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        Transform attackPosition, D_MeleeAttackState stateData, DemonArcher1 demonArcher1)
        : base(enemy, enemyStateMachine, animBoolName, attackPosition, stateData)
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

        if (isAnimationFinished)
        {
            if (Time.time < lastTimeAttack + attackCoolDown)
            {
                enemyStateMachine.ChangeState(demonArcher1.playerDetectedState);
                return;
            }

            if (isPlayerIsMinAgroRange)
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