using UnityEngine;

public class HellKnight_MoveState : MoveState
{
    private HellKnight hellKnight;

    public HellKnight_MoveState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_MoveState stateData, HellKnight hellKnight) : base(enemy, enemyStateMachine, animBoolName, stateData)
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

        if (enemy.CheckPlayerInMinAgroRange())
        {
            enemyStateMachine.ChangeState(hellKnight.playerDetectedState);
        }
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
