using UnityEngine;

// Phát hiện người chơi
public class PlayerDetectedState : EnemyState
{
    protected D_PlayerDetectedState stateData;

    protected bool isPlayerInMinAgroRange; // kiểm tra xem player có nằm trong tầm đánh không
    protected bool isPlayerInMaxAgroRange; // kiểm tra xem player có nằm trong tầm xa không
    protected bool performLongRangeAction; // tấn công tầm xa
    protected bool performCloseRangeAction; // tấn công cận chiến
    protected bool isDetectingLedge; // mép vực

    public PlayerDetectedState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_PlayerDetectedState stateData) : base(
        enemy, enemyStateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void Enter()
    {
        base.Enter();

        performLongRangeAction = false;
        core.Movement.SetVelocityX(0f);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();
        isPlayerInMaxAgroRange = enemy.CheckPlayerInMaxAgroRange();
        performCloseRangeAction = enemy.CheckPlayerInCloseRangeAction();
        isDetectingLedge = core.CollisionSenses.LedgeVertical;

        // giữ tốc độ bằng 0 
        core.Movement.SetVelocityX(0f);
        // sau 1 khoảng thời gian thì sẽ thực hiện tấn công tầm xa
        if (Time.time >= startTime + stateData.longRangeActionTime)
        {
            performLongRangeAction = true;
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}