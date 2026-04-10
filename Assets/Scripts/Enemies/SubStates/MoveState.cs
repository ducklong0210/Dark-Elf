using UnityEngine;

public class MoveState : EnemyState
{
    protected D_MoveState stateData;
    public MoveState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_MoveState stateData) : base(enemy, enemyStateMachine, animBoolName)
    {
        this.stateData = stateData;
    }
    public override void Enter()
    {
        base.Enter();
        core.Movement.SetVelocityX(stateData.movementSpeed * core.Movement.FacingDirection);
        
    }

    public override void Exit()
    {
        base.Exit();
    }
    
    public override void Update()
    {
        base.Update();

        if (enemy.CheckPlayerInMinAgroRange())
        {
            enemyStateMachine.ChangeState(enemy.enem);
        }
        
        core.Movement.SetVelocityX(stateData.movementSpeed * core.Movement.FacingDirection);
        if (core.Movement.FacingDirection == 1 && enemy.transform.position.x >= enemy.startPos.x + stateData.moveDistance)
        {
            ChangeToIdleState();
        }
        else if (core.Movement.FacingDirection == -1 && enemy.transform.position.x <= enemy.startPos.x - stateData.moveDistance)
        {
            ChangeToIdleState();
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
    private void ChangeToIdleState()
    {
        enemy.enemyIdleState.SetFlipAfterIdle(true,this);
        enemyStateMachine.ChangeState(enemy.enemyIdleState);
    }

}
