using UnityEngine;

public class HurtState : EnemyState
{
    protected D_HurtState stateData;

    public HurtState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_HurtState stateData) : base(enemy,
        enemyStateMachine, animBoolName)
    {
        this.stateData = stateData;
    }
    public override void Enter()
    {
        base.Enter();
        core.Movement.SetVelocityX(0f);
    }

    public override void Exit()
    {
        base.Exit();
    }
    
    public override void Update()
    {
        base.Update();
        
        // Sau khi hurtTime trôi qua → chuyển về MoveState
        if (Time.time >= startTime + stateData.hurtTime)
        {
            enemyStateMachine.ChangeState(enemy.enemyMoveState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
    
    
}
