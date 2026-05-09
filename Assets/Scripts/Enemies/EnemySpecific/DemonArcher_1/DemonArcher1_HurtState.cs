using UnityEngine;

public class DemonArcher1_HurtState : HurtState
{
    private DemonArcher1 demonArcher1;

    public DemonArcher1_HurtState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_HurtState stateData, DemonArcher1 demonArcher1) : base(enemy, enemyStateMachine, animBoolName, stateData)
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