using UnityEngine;

public class LookForPlayerState : EnemyState
{
    protected D_LookForPlayerState stateData;

    protected bool isPlayerInMinAgroRange;
    protected bool isAllTurnsDone;
    protected bool isAllTurnsTimeDone;

    protected float lastTurnTime;
    protected int amountOfTurnsDone;

    public LookForPlayerState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        D_LookForPlayerState stateData) : base(enemy, enemyStateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void Enter()
    {
        base.Enter();
        isAllTurnsDone = false;
        isAllTurnsTimeDone = false;
        lastTurnTime = startTime;
        amountOfTurnsDone = 0;

        core.Movement.SetVelocityX(0f);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        // reset vận tốc
        core.Movement.SetVelocityX(0f);
        // check khoảng cách tối thiểu tới player
        isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();
        // sau 1 khoảng thời gian thì sẽ thực hiện quay đầu
        if (!isAllTurnsDone)
        {
            if (Time.time >= lastTurnTime + stateData.timeBetweenTurns)
            {
                core.Movement.Flip();
                lastTurnTime = Time.time;
                amountOfTurnsDone++;
            }

            if (amountOfTurnsDone >= stateData.amountOfTurns)
            {
                isAllTurnsDone = true;
            }
        }
        else if (Time.time >= lastTurnTime + stateData.timeBetweenTurns)
        {
            isAllTurnsTimeDone = true;
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}