using UnityEngine;

public class Succubus_LookForPlayerState : LookForPlayerState
{
    private Succubus succubus;
    private float checkTime = 0.2f;
    private float lastCheckTime; // mốc tgian cuối cùng khi thấy player
    public Succubus_LookForPlayerState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_LookForPlayerState stateData,
        Succubus succubus) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.succubus = succubus;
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
                enemyStateMachine.ChangeState(succubus.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(succubus.enemyMoveState);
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
