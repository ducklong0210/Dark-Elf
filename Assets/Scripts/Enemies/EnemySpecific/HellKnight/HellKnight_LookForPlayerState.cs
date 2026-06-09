using UnityEngine;

public class HellKnight_LookForPlayerState : LookForPlayerState
{
    private HellKnight hellKnight;
    private float checkTime = 0.2f;
    private float lastCheckTime; // mốc tgian cuối cùng khi thấy player

    public HellKnight_LookForPlayerState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_LookForPlayerState stateData, HellKnight hellKnight) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.hellKnight = hellKnight;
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
                enemyStateMachine.ChangeState(hellKnight.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(hellKnight.enemyMoveState);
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
