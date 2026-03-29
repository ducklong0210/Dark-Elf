using UnityEngine;

public class DeadState : EnemyState
{
    protected D_DeadState stateData;
    public DeadState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_DeadState stateData) : base(enemy, enemyStateMachine, animBoolName)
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
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
    
    
}
