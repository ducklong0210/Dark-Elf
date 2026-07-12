// AggressiveWeapon: Vũ khí cận chiến gây sát thương và đẩy lùi (Knockback) lên kẻ địch trong vùng hitbox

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
    // Gọi từ hoạt ảnh chém trúng kẻ địch để gây dame
    public override void AnimationActionTrigger()
    {
        base.AnimationActionTrigger();
        CheckMeleeAttack();
    }

    // Tính toán sát thương tổng quát và áp dụng sát thương/đẩy lùi cho toàn bộ địch trong vùng phát hiện
    private void CheckMeleeAttack()
    {
        WeaponAttackDetails attackDetails = aggressiveWeaponData.attackDetails;
        int totalDamage = attackDetails.damageAmount;
        if (Player.instance.stateMachine.CurrentState is PlayerKickState)
        {
            totalDamage = SaveManager.instance.currentPlayerData.damage;
        }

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

    // Thêm kẻ địch vừa đi vào vùng hitbox của vũ khí vào danh sách chờ gây sát thương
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

    // Xóa kẻ địch đã đi ra ngoài vùng hitbox của vũ khí khỏi danh sách
    public void RemoveFromDetected(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            detectedDamageables.Remove(damageable);
        }

        // Xóa khỏi danh sách bị đẩy lùi
        IKnockbackable knockbackable = collision.GetComponentInParent<IKnockbackable>();
        if (knockbackable != null)
        {
            detectedKnockbackables.Remove(knockbackable);
        }
    }
}