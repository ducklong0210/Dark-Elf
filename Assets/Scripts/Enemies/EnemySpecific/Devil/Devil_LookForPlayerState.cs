using UnityEngine;

public class Devil_LookForPlayerState : LookForPlayerState
{
    private Devil devil;
    private float checkTime = 0.2f;
    private float lastCheckTime; // mốc tgian cuối cùng khi thấy player
    
    public Devil_LookForPlayerState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_LookForPlayerState stateData, Devil devil) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.devil = devil;
    }

    public override void Enter()
    {
        base.Enter();
        lastCheckTime = Time.time;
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
                enemyStateMachine.ChangeState(devil.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(devil.enemyMoveState);
            }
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
