using UnityEngine;

public class LookForPlayerState : EnemyState
{
    protected D_LookForPlayerState stateData;

    protected bool isPlayerInMinAgroRange;
    public LookForPlayerState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_LookForPlayerState stateData) : base(enemy, enemyStateMachine, animBoolName)
    {
        this.stateData = stateData;
    }
    
    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }
    
    public override void Update()
    {
        base.Update();
        
        core.Movement.SetVelocityX(0f); 
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();
    }
    
}
