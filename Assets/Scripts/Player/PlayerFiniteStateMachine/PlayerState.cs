using UnityEngine;

public abstract class PlayerState : IState
{
    protected Player player;
    protected PlayerStateMachine stateMachine;
    protected Core core;
    protected Animator anim;
    protected Rigidbody2D rb;
    protected bool isAbilityDone;
    protected bool JumpPressed
    {
        get => player.jumpPressed;
        set => player.jumpPressed = value;
    }

    protected bool JumpReleased
    {
        get => player.jumpReleased;
        set => player.jumpReleased = value;
    }

    protected bool AttackPressed
    {
        get => player.attackPressed;
        set => player.attackPressed = value;
    }

    protected bool KickPressed
    {
        get => player.kickPressed;
        set => player.kickPressed = value;
    }

    protected bool RunPressed
    {
        get => player.runPressed;
    }

    public PlayerState(Player player)
    {
        this.player = player;
        this.anim = player.anim;
        // this.rb = player.rb;
        this.stateMachine = player.stateMachine;
        this.core = player.core;
    }

    public virtual void Enter()
    {
    }

    public virtual void Exit()
    {
    }

    public virtual void Update()
    {
    }

    public virtual void FixedUpdate()
    {
    }
    public virtual void AnimationFinishTrigger()
    {
        isAbilityDone = true;
    }
}