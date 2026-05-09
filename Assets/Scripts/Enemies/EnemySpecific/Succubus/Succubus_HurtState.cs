using UnityEngine;

public class Succubus_HurtState : HurtState
{
    private Succubus succubus;

    public Succubus_HurtState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_HurtState stateData,
        Succubus succubus) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.succubus = succubus;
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