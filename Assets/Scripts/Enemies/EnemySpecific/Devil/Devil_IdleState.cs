using UnityEngine;

public class Devil_IdleState : IdleState
{
    private Devil devil;

    public Devil_IdleState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_IdleState stateData,
        Devil devil) :
        base(enemy, enemyStateMachine, animBoolName, stateData)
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