using UnityEngine;

public class DemonArcher1_RangedAttackState : RangedAttackState
{
    private DemonArcher1 demonArcher1;

    public DemonArcher1_RangedAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, Transform attackPosition, D_RangedAttackState stateData,DemonArcher1 demonArcher1)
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
