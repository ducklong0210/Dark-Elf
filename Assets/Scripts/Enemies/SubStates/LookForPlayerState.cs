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
        core.Movement.SetVelocityX(0f);
    }

    public override void Exit()
    {
        base.Exit();
    }
    
    public override void Update()
    {
        base.Update();
        core.Movement.SetVelocityX(0f);
        isPlayerInMinAgroRange = enemy.CheckPlayerInMinAgroRange();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
    
}
