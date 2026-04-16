using UnityEngine;

public class PlayerDeathState : PlayerState
{
    public PlayerDeathState(Player player,PlayerStateMachine stateMachine) : base(player,stateMachine) { }

    public override void Enter()
    {
        base.Enter();
        
        
    }

    public override void Update()
    {
        base.Update();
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
