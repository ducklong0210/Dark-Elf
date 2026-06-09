using UnityEngine;

public class Boss_DeadState : DeadState
{
    private Boss boss;

    public Boss_DeadState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_DeadState stateData, Boss boss) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.boss = boss;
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
