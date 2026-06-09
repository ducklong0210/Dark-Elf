public class HellKnight_HurtState : HurtState
{
    private HellKnight hellKnight;

    public HellKnight_HurtState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_HurtState stateData, HellKnight hellKnight) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.hellKnight = hellKnight;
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
