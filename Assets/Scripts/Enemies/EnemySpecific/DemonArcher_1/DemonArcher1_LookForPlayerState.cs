using UnityEngine;

public class DemonArcher1_LookForPlayerState : LookForPlayerState
{
    private DemonArcher1 demonArcher1;
    private float checkTime = 0.2f;
    private float lastCheckTime; // mốc tgian cuối cùng khi thấy player

    public DemonArcher1_LookForPlayerState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_LookForPlayerState stateData, DemonArcher1 demonArcher1) : base(enemy, enemyStateMachine, animBoolName,
        stateData)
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

        // tìm người chơi theo khoảng thời gian
        if (Time.time >= lastCheckTime + checkTime)
        {
            isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();

            if (isPlayerInMinAgroRange)
            {
                enemyStateMachine.ChangeState(demonArcher1.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(demonArcher1.enemyMoveState);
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