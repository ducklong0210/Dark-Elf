public class HellKnight_IdleState : IdleState
{
    private HellKnight hellKnight;

    public HellKnight_IdleState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_IdleState stateData, HellKnight hellKnight) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
