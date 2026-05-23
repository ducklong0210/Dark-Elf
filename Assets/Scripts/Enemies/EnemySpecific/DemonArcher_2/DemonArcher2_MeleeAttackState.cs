using UnityEngine;

public class DemonArcher2_MeleeAttackState : MeleeAttackState
{
    private DemonArcher2 demonArcher2;

    public DemonArcher2_MeleeAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        Transform attackPosition, D_MeleeAttackState stateData, DemonArcher2 demonArcher2)
        : base(enemy, enemyStateMachine, animBoolName, attackPosition, stateData)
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

        if (isAnimationFinished)
        {
            if (Time.time < lastTimeAttack + attackCoolDown)
            {
                enemyStateMachine.ChangeState(demonArcher2.playerDetectedState);
                return;
            }

            if (isPlayerIsMinAgroRange)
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