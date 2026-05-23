using UnityEngine;

public class DemonArcher2_IdleState : IdleState
{
    private DemonArcher2 demonArcher2;

    public DemonArcher2_IdleState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_IdleState stateData, DemonArcher2 demonArcher2) : base(enemy, enemyStateMachine, animBoolName, stateData)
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