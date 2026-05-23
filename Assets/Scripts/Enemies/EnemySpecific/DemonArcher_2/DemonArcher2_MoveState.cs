using UnityEngine;

public class DemonArcher2_MoveState : MoveState
{
    private DemonArcher2 demonArcher2;

    public DemonArcher2_MoveState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_MoveState stateData, DemonArcher2 demonArcher2) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
        if (enemy.CheckPlayerInMinAgroRange())
        {
            enemyStateMachine.ChangeState(demonArcher2.playerDetectedState);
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