using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// AggressiveWeapon: Weapon có khả năng gây dame và knockback
// Nhận danh sách mục tiêu từ WeaponHitboxToWeapon (qua trigger collider)
// Gây dame khi Animation Event gọi AnimationActionTrigger()
public class AggressiveWeapon : Weapon
{
     protected SO_AggressiveWeaponData aggressiveWeaponData;

    private List<IDamageable> detectedDamageables = new List<IDamageable>();
    private List<IKnockbackable> detectedKnockbackables = new List<IKnockbackable>();

    protected virtual void Awake()
    {
        base.Awake();
        if (weaponData is SO_AggressiveWeaponData data)
        {
            aggressiveWeaponData = data;
        }
        else
        {
            Debug.LogError("Lỗi data weapon!");
        }
    }

    // Gọi từ WeaponAnimationToWeapon → Animation Event (frame chém chạm vào enemy)
    public override void AnimationActionTrigger()
    {
        base.AnimationActionTrigger();
        CheckMeleeAttack();
    }

    private void CheckMeleeAttack()
    {
        // Không dùng mảng và attackCounter nữa, lấy thẳng AttackDetails duy nhất
        WeaponAttackDetails attackDetails = aggressiveWeaponData.attackDetails;

        // Gây sát thương
        foreach (IDamageable target in detectedDamageables.ToList())
        {
            target.Damage(attackDetails.damageAmount);
        }

        // đẩy lùi
        foreach (IKnockbackable target in detectedKnockbackables.ToList())
        {
            target.Knockback(attackDetails.knockbackAngle, attackDetails.knockbackStrength, core.Movement.FacingDirection);
        }
    }

    // khi collider của hitbox chạm vào enemy
    public void AddToDetected(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponentInParent<IDamageable>();
        if (damageable != null) detectedDamageables.Add(damageable);

        IKnockbackable knockbackable = collision.GetComponentInParent<IKnockbackable>();
        if (knockbackable != null) detectedKnockbackables.Add(knockbackable);
    }

    //  khi collider rời khỏi vùng hitbox — xoá mục tiêu khỏi danh sách
    public void RemoveFromDetected(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponentInParent<IDamageable>();
        if (damageable != null) detectedDamageables.Remove(damageable);

        IKnockbackable knockbackable = collision.GetComponentInParent<IKnockbackable>();
        if (knockbackable != null) detectedKnockbackables.Remove(knockbackable);
    }
}
