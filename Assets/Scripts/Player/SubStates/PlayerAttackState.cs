using UnityEngine;

public class PlayerAttackState : PlayerState
{
    private Weapon weapon;
    private bool isRunningAttack;
    
    private float velocityToSet;
    private bool setVelocity;
    private bool shouldCheckFlip;

    public PlayerAttackState(Player player,Weapon weapon) : base(player)
    {
        this.weapon = weapon;
        // khởi tạo weapon
        this.weapon.InitializeWeapon(this, player.core);
    }

    public override void Enter()
    {
        base.Enter();
        isAbilityDone = false;
        setVelocity = false;
        shouldCheckFlip = true; 
        AttackPressed = false;
        weapon.EnterWeapon(); // Kích hoạt vũ khí
        anim.SetBool("isRunning", false);
        // Kiểm tra đầu vào di chuyển 
        if (Mathf.Abs(player.moveInput.x) > 0.1f)
        {
            //di chuyển ->  tấn công dạng chạy tấn công
            isRunningAttack = true;
            anim.SetBool("isRunningAttack",true); // Gọi animation chạy tấn công trong Animator
        }
        else
        {
            //không di chuyển -> tấn công thường
            isRunningAttack = false;
            anim.SetBool("isAttacking",true); // Gọi animation tấn công thường trong Animator
        }
    }

    public override void Update()
    {
        base.Update();
        
        // quay mặt
        if (shouldCheckFlip)
        {
            int xInput = Mathf.RoundToInt(player.moveInput.x);
            core.Movement.CheckIfShouldFlip(xInput);
        }
        
        if (isAbilityDone)
        {
            if (AttackPressed)
            {
                stateMachine.ChangeState(player.attackState);
                return;
            }
            
            if (KickPressed)
            {
                stateMachine.ChangeState(player.kickState);
                return;
            }

            if (Mathf.Abs(player.moveInput.x) > 0.1f)
            {
                stateMachine.ChangeState(player.runState);
            }
            else
            {
                stateMachine.ChangeState(player.idleState);
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        float facingDirection = player.transform.localScale.x > 0 ? 1 : -1;
        if (setVelocity)
        {
            // rb.linearVelocity = new Vector2(velocityToSet * facingDirection, rb.linearVelocity.y);
            core.Movement.SetVelocityX(velocityToSet * core.Movement.FacingDirection);
        }
        else if (isRunningAttack)
        {
            // Giữ cho nhân vật trượt đi một đoạn theo hướng mặt 
            // float speed = player.runSpeed * player.transform.localScale.x * 0.8f;
            // rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            float speed = player.runSpeed * 0.8f;
            core.Movement.SetVelocityX(speed * core.Movement.FacingDirection);
        }
        else
        {
            core.Movement.SetVelocityX(0f);
        }
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool("isAttacking",false);
        anim.SetBool("isRunningAttack",false);
        weapon.ExitWeapon();
    }
    
    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public void SetPlayerVelocity(float velocity)
    {
        velocityToSet = velocity;
        setVelocity = true;
    }

    public void SetFlipCheck(bool value)
    {
        shouldCheckFlip = value;
    }
}