using UnityEngine;

public class DemonArcher1_MoveState : MoveState
{
    private DemonArcher1 demonArcher1;

    public DemonArcher1_MoveState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_MoveState stateData, DemonArcher1 demonArcher1) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
        if (enemy.CheckPlayerInMinAgroRange())
        {
            enemyStateMachine.ChangeState(demonArcher1.playerDetectedState);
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