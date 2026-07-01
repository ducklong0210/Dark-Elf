using UnityEngine;

public abstract class PlayerState : IState
{
    protected Player player;
    protected PlayerStateMachine stateMachine;
    protected Core core;
    protected Animator anim;
    protected bool isAnimationFinished; // check animation has finished
    protected bool isExitingState;

    // các biến để check input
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

    protected bool DashPressed
    {
        get => player.dashPressed;
        set => player.dashPressed = value;
    }

    public PlayerState(Player player, PlayerStateMachine stateMachine)
    {
        this.player = player;
        this.anim = player.anim;
        this.stateMachine = stateMachine;
        core = player.core;
    }

    public virtual void Enter()
    {
        isAnimationFinished = false;
        isExitingState = false;
    }

    public virtual void Exit()
    {
        isExitingState = true;
    }

    public virtual void Update()
    {
    }

    public virtual void FixedUpdate()
    {
    }

    public virtual void AnimationFinishTrigger()
    {
        isAnimationFinished = true;
    }

    // kiểm tra nhảy
    protected bool CheckJump()
    {
        // nếu press jump và có coyote time thì chuyển sang trạng thái jump
        if (player.jumpBufferTimeCounter > 0f && player.coyoteTimeCounter > 0f)
        {
            player.jumpBufferTimeCounter = 0f;
            player.coyoteTimeCounter = 0f;
            JumpPressed = false;
            stateMachine.ChangeState(player.jumpState);
            return true;
        }

        return false;
    }
}