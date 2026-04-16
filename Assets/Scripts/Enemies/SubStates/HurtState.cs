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
        
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
    
    
}
