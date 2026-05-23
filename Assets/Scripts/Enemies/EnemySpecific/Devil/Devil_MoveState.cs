using UnityEngine;

public class Devil_MoveState : MoveState
{
    private Devil devil;

    public Devil_MoveState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_MoveState stateData,
        Devil devil) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
        if (enemy.CheckPlayerInMinAgroRange())
        {
            enemyStateMachine.ChangeState(devil.playerDetectedState);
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
