using UnityEngine;

public class PlayerHurtState : PlayerState
{
    public PlayerHurtState(Player player) : base(player){ }
    
    public override void Enter()
    {
        base.Enter();
        if ( player != null )
        {
            anim.SetTrigger("isHurt");
        }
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
