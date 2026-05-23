using UnityEngine;

public class DemonArcher2_HurtState : HurtState
{
    private DemonArcher2 demonArcher2;

    public DemonArcher2_HurtState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_HurtState stateData, DemonArcher2 demonArcher2) : base(enemy, enemyStateMachine, animBoolName, stateData)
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