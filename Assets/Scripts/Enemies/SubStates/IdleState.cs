using UnityEngine;

public class IdleState : EnemyState
{
    protected D_IdleState stateData;

    protected bool flipAfterIdle; // lật mặt sau khi đứng yên
    protected bool isIdleTimeOver; // thời gian đứng yên đã hết
    protected bool isPlayerInMinAgroRange;

    protected float idleTime;
    protected EnemyState stateAfterIdle; // lưu trạng thái tieps theo

    public IdleState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_IdleState stateData) :
        base(enemy,
            enemyStateMachine, animBoolName)
    {
        this.stateData = stateData;
    }


    public override void Enter()
    {
        base.Enter();
        core.Movement.SetVelocityX(0f);
        isIdleTimeOver = false;
        SetRandomIdleTime();
    }

    public override void Exit()
    {
        base.Exit();
        if (flipAfterIdle)
        {
            core.Movement.Flip();
        }
    }

    public override void Update()
    {
        base.Update();
        core.Movement.SetVelocityX(0f);
        // chuyển sang trạng thái run khi hết tgian random của idle mặc định trả về trạng thái run
        if (Time.time > startTime + idleTime)
        {
            isIdleTimeOver = true;
            if (stateAfterIdle != null)
            {
                enemyStateMachine.ChangeState(stateAfterIdle);
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    // dùng khi cần lật mặt sau khi hết thời gian idle để chuyển sang trạng thái khác
    public void SetFlipAfterIdle(bool flip, EnemyState nextState)
    {
        flipAfterIdle = flip;
        stateAfterIdle = nextState;
    }

    // Random thời gian đứng yên dựa vào Data 
    private void SetRandomIdleTime()
    {
        idleTime = Random.Range(stateData.minIdleTime, stateData.maxIdleTime);
    }
}