public class Boss_HurtState : HurtState
{
    private Boss boss;

    public Boss_HurtState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_HurtState stateData, Boss boss) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
