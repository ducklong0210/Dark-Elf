public class Boss_IdleState : IdleState
{
    private Boss boss;

    public Boss_IdleState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_IdleState stateData, Boss boss) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
