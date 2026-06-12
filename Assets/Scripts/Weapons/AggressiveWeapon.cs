using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AggressiveWeapon : Weapon
{
    protected SO_AggressiveWeaponData aggressiveWeaponData;

    private List<IDamageable> detectedDamageables = new List<IDamageable>();
    private List<IKnockbackable> detectedKnockbackables = new List<IKnockbackable>();

    public override void Awake()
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
        WeaponAttackDetails attackDetails = aggressiveWeaponData.attackDetails;

        int totalDamage = attackDetails.damageAmount;
        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            totalDamage += SaveManager.instance.currentPlayerData.damage;
        }

        // Gây sát thương
        foreach (IDamageable target in detectedDamageables.ToList())
        {
            target.Damage(totalDamage);
        }

        // đẩy lùi
        foreach (IKnockbackable target in detectedKnockbackables.ToList())
        {
            target.Knockback(attackDetails.knockbackAngle, attackDetails.knockbackStrength,
                core.Movement.FacingDirection);
        }
    }

    public void AddToDetected(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponentInParent<IDamageable>();
        if (damageable != null && !detectedDamageables.Contains(damageable))
        {
            detectedDamageables.Add(damageable);
        }

        IKnockbackable knockbackable = collision.GetComponentInParent<IKnockbackable>();
        if (knockbackable != null && !detectedKnockbackables.Contains(knockbackable))
        {
            detectedKnockbackables.Add(knockbackable);
        }
    }

    // Khi collider rời khỏi vùng hitbox — xoá mục tiêu khỏi danh sách
    public void RemoveFromDetected(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            detectedDamageables.Remove(damageable);
        }

        IKnockbackable knockbackable = collision.GetComponentInParent<IKnockbackable>();
        if (knockbackable != null)
        {
            detectedKnockbackables.Remove(knockbackable);
        }
    }
}