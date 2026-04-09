using UnityEngine;
public class WeaponAnimationToWeapon : MonoBehaviour
{
    private Weapon weapon;

    private void Awake()
    {
        weapon = GetComponentInChildren<Weapon>(true);
        if (weapon == null)
        {
            Debug.LogError("WeaponAnimationToWeapon: Không tìm thấy Weapon trên GameObject này hoặc children!");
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
