using UnityEngine;

public class PlayerDeathState : PlayerState
{
    public PlayerDeathState(Player player,PlayerStateMachine stateMachine) : base(player,stateMachine) { }

    public override void Enter()
    {
        base.Enter();
        
        anim.SetTrigger("isDeath");
        player.audioManager.PlaySFX(player.audioManager.playerDeathClip);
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
