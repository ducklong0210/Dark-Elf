// WeaponAnimationToWeapon: Lớp trung gian chuyển tiếp các sự kiện hoạt ảnh từ Animator của Player sang Weapon

using UnityEngine;

public class WeaponAnimationToWeapon : MonoBehaviour
{
    [SerializeField] private Weapon weapon;

    private void Awake()
    {
        // Nếu chưa gán trong Inspector thì tự tìm (fallback)
        if (weapon == null)
        {
            weapon = GetComponentInChildren<Weapon>(true);
        }

        if (weapon == null)
        {
            Debug.LogError($"\n→ Chưa tìm thấy Weapon! ");
        }
    }

    // gắn vào frame CHÉM CHẠM gây dame
    public void AnimationActionTrigger()
    {
        if (weapon != null) weapon.AnimationActionTrigger();
    }

    //gắn vào frame CUỐI CLIP báo AttackState animation đã xong
    public void AnimationFinishTrigger()
    {
        if (weapon != null) weapon.AnimationFinishTrigger();

        // Báo kết thúc cho State hiện tại của Player
        if (Player.instance != null && Player.instance.stateMachine != null &&
            Player.instance.stateMachine.CurrentState != null)
        {
            Player.instance.stateMachine.CurrentState.AnimationFinishTrigger();
        }
    }

    //  bắt đầu di chuyển theo đòn đánh
    public void AnimationStartMovementTrigger()
    {
        if (weapon != null) weapon.AnimationStartMovementTrigger();
    }

    //  dừng di chuyển
    public void AnimationStopMovementTrigger()
    {
        if (weapon != null) weapon.AnimationStopMovementTrigger();
    }

    public void AnimationTurnOffFlipTrigger()
    {
        if (weapon != null) weapon.AnimationTurnOffFlipTrigger();
    }

    public void AnimationTurnOnFlipTigger()
    {
        if (weapon != null) weapon.AnimationTurnOnFlipTigger();
    }
}