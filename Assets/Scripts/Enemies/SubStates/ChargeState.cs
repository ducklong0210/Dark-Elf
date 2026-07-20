using UnityEngine;

// lao tơi player
public class ChargeState : EnemyState
{
    public D_ChargeState stateData;

    protected bool isPlayerInMinAgroRange; // check player trong khoảng cách gần nhất
    protected bool isDetectingLedge; // mép vực
    protected bool isDetectingWall; // tường
    protected bool isChargeTimeOver; // thời gian mà quái lao tới player
    protected bool performCloseRangeAction; // hành động tầm gần

    public ChargeState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_ChargeState stateData) :
        base(enemy, enemyStateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void Enter()
    {
        base.Enter();

        isChargeTimeOver = false;
        // tốc độ lao tới player
        core.Movement.SetVelocityX(stateData.chargeSpeed * core.Movement.FacingDirection);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        // check player
        isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();
        performCloseRangeAction = enemy.CheckPlayerInCloseRangeAction();
        isDetectingLedge = core.CollisionSenses.LedgeVertical;
        isDetectingWall = core.CollisionSenses.WallFront;


        core.Movement.SetVelocityX(stateData.chargeSpeed * core.Movement.FacingDirection);
        if (Time.time >= startTime + stateData.chargeTime)
        {
            isChargeTimeOver = true;
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}