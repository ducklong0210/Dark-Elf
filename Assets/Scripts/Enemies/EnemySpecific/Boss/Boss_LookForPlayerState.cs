using UnityEngine;

public class Boss_LookForPlayerState : LookForPlayerState
{
    private Boss boss;
    private float checkTime = 0.2f;
    private float lastCheckTime; // mốc tgian cuối cùng khi thấy player

    public Boss_LookForPlayerState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_LookForPlayerState stateData, Boss boss) : base(enemy, enemyStateMachine, animBoolName,
        stateData)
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

        // tìm người chơi theo khoảng thời gian
        if (Time.time >= lastCheckTime + checkTime)
        {
            isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();

            if (isPlayerInMinAgroRange)
            {
                enemyStateMachine.ChangeState(boss.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(boss.enemyMoveState);
            }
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
