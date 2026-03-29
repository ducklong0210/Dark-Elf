using UnityEngine;
public class WeaponAnimationToWeapon : MonoBehaviour
{
    private Weapon weapon;

    private void Start()
    {
        weapon = GetComponentInChildren<Weapon>(true);
        if (weapon == null)
        {
            Debug.LogError("WeaponAnimationToWeapon: Không tìm thấy Weapon trên parent GameObject!");
        }
    }

    // gắn vào frame CHÉM CHẠM gây dame
    public void AnimationActionTrigger() { weapon.AnimationActionTrigger(); }

    //gắn vào frame CUỐI CLIP báo AttackState animation đã xong
    public void AnimationFinishTrigger() { weapon.AnimationFinishTrigger(); }
    //  bắt đầu di chuyển theo đòn đánh
    
    public void AnimationStartMovementTrigger() { weapon.AnimationStartMovementTrigger(); }
    
    //  dừng di chuyển
    public void AnimationStopMovementTrigger() { weapon.AnimationStopMovementTrigger(); }
    
    public void AnimationTurnOffFlipTrigger() { weapon.AnimationTurnOffFlipTrigger(); }
    public void AnimationTurnOnFlipTigger() { weapon.AnimationTurnOnFlipTigger(); }
}
