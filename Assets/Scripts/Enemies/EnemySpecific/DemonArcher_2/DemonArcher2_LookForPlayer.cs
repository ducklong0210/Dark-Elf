using UnityEngine;

public class DemonArcher2_LookForPlayerState : LookForPlayerState
{
    private DemonArcher2 demonArcher2;
    private float checkTime = 0.2f;
    private float lastCheckTime; // mốc tgian cuối cùng khi thấy player

    public DemonArcher2_LookForPlayerState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_LookForPlayerState stateData, DemonArcher2 demonArcher2) : base(enemy, enemyStateMachine, animBoolName,
        stateData)
    {
        this.demonArcher2 = demonArcher2;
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
                enemyStateMachine.ChangeState(demonArcher2.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(demonArcher2.enemyMoveState);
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