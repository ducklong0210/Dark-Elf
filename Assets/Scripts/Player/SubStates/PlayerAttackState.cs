using UnityEngine;

public class PlayerAttackState : PlayerState
{
    private Weapon weapon;
    private bool isRunningAttack;

    private float velocityToSet;
    private bool setVelocity;
    private bool shouldCheckFlip;

    public PlayerAttackState(Player player, PlayerStateMachine stateMachine, Weapon weapon) : base(player, stateMachine)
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
            anim.SetBool("isAttacking", true);

        // Kích hoạt vũ khí
        weapon.EnterWeapon();
        // Tắt animation chạy (nếu đang bật từ RunState)
        // anim.SetBool("isRunning", false);
        // Kiểm tra đầu vào di chuyển 
        // if (Mathf.Abs(player.moveInput.x) > 0.1f)
        // {
        //     //di chuyển ->  tấn công dạng chạy tấn công
        //     isRunningAttack = true;
            // anim.SetBool("isRunningAttack", true);
        // }
        // else
        // {
        //     // Đứng yên → Normal Attack
        //     core.Movement.SetVelocityX(0f);
        //     isRunningAttack = false;
        //     anim.SetBool("isRunningAttack", false);
        //     anim.SetBool("isAttacking", true);
        // }

        if (player.audioManager != null)
        {
            player.audioManager.PlaySFX(player.audioManager.playerAttackClip);
        }
    }

    public override void Update()
    {
        base.Update();

        // Kiểm tra flip hướng trong lúc attack 
        if (shouldCheckFlip)
        {
            int xInput = Mathf.RoundToInt(player.moveInput.x);
            core.Movement.CheckIfShouldFlip(xInput);
        }

        // Chỉ cho phép chuyển state sau khi animation attack kết thúc
        if (isAbilityDone)
        {
            if (AttackPressed)
            {
                AttackPressed = false;
                stateMachine.ChangeState(player.attackState);
                return;
            }

            if (KickPressed)
            {
                KickPressed = false;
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
        if (setVelocity)
        {
            // Velocity được set bởi Animation Event (AnimationStartMovementTrigger)
            core.Movement.SetVelocityX(velocityToSet * core.Movement.FacingDirection);
        }
        else if (isRunningAttack)
        {
            // Running Attack: nhân vật trượt nhẹ về phía trước (80% run speed)
            float speed = player.runSpeed * 0.8f;
            core.Movement.SetVelocityX(speed * core.Movement.FacingDirection);
        }
        else
        {
            // Normal Attack: đứng yên
            core.Movement.SetVelocityX(0f);
        }
    }

    public override void Exit()
    {
        base.Exit();
        // Reset cả 2 animation bool khi thoát
        anim.SetBool("isAttacking", false);
        // anim.SetBool("isRunningAttack", false);
        weapon.ExitWeapon();
    }

    // Được gọi từ WeaponAnimationToWeapon → Weapon → đây
    // Đánh dấu animation đã xong → cho phép chuyển state
    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger(); // isAbilityDone = true
    }

    // Được gọi từ Animation Event qua WeaponAnimationToWeapon
    // để đẩy nhân vật theo đòn (AnimationStartMovementTrigger)
    public void SetPlayerVelocity(float velocity)
    {
        velocityToSet = velocity;
        setVelocity = true;
    }

    // Gọi khi AnimationStopMovementTrigger
    // Reset velocity về 0 (hoặc running speed nếu running attack)
    public void StopPlayerVelocity()
    {
        setVelocity = false;
    }

    public void SetFlipCheck(bool value)
    {
        shouldCheckFlip = value;
    }
}