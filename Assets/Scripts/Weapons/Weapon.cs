// Weapon: Lớp cơ sở cho toàn bộ vũ khí của nhân vật, chứa các logic kích hoạt và hoạt ảnh

using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] protected SO_Data weaponData;
    protected Animator anim;
    protected PlayerAttackState attackState;
    protected Core core;

    public virtual void Awake()
    {
        anim = GetComponentInParent<Animator>();
        gameObject.SetActive(false);
    }

    // Gọi khi bắt đầu vào trạng thái tấn công bằng vũ khí này
    public virtual void EnterWeapon()
    {
        gameObject.SetActive(true);
    }

    // Gọi khi Player thoát AttackState
    // Gọi khi thoát khỏi trạng thái tấn công
    public virtual void ExitWeapon()
    {
        gameObject.SetActive(false);
    }

    public void InitializeWeapon(PlayerAttackState state, Core core)
    {
        this.attackState = state;
        this.core = core;
    }

    public virtual void AnimationFinishTrigger()
    {
        attackState.AnimationFinishTrigger();
    }

    public virtual void AnimationActionTrigger()
    {
    }

    // Bắt đầu đẩy nhân vật theo đòn đánh (từ Animation Event)
    public virtual void AnimationStartMovementTrigger()
    {
        attackState.SetPlayerVelocity(weaponData.movementSpeed);
    }

    public virtual void AnimationStopMovementTrigger()
    {
        attackState.StopPlayerVelocity();
    }

    public virtual void AnimationTurnOffFlipTrigger()
    {
        attackState.SetFlipCheck(false);
    }

    public virtual void AnimationTurnOnFlipTigger()
    {
        attackState.SetFlipCheck(true);
    }
}