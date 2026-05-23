using UnityEngine;

public class DemonArcher2_RangedAttackState : RangedAttackState
{
    private DemonArcher2 demonArcher2;

    public DemonArcher2_RangedAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        Transform attackPosition, D_RangedAttackState stateData, DemonArcher2 demonArcher2)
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