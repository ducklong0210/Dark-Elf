using UnityEngine;

public class Boss_MoveState : MoveState
{
    private Boss boss;

    public Boss_MoveState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_MoveState stateData, Boss boss) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
        if (enemy.CheckPlayerInMinAgroRange())
        {
            enemyStateMachine.ChangeState(boss.playerDetectedState);
        }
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
