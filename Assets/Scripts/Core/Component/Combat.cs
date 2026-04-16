using System;
using UnityEngine;

public class Combat : CoreComponent, IDamageable, IKnockbackable
{
    private bool isKnokbackActive;
    private float knokbackStartTime;

    // Entity bên ngoài (Player/Enemy) đăng ký vào đây để nhận thông báo khi bị dame
    // → Player.cs sẽ subscribe: core.Combat.OnDamaged += OnTakeDamage
    public event Action OnDamaged;
    public event Action OnDie;

    public void LogicUpdate()
    {
        CheckKnokback();
    }

    public void Damage(float damage)
    {
        Debug.Log(core.transform.parent.name + " Damaged: " + damage);

        // Gọi PlayerHealth nếu đây là Player (singleton)
        // Combat.cs dùng chung cho cả Enemy — nên check null trước
        if (PlayerHealth.gI() != null)
        {
            PlayerHealth.gI().AttackPlayer(damage);
        }

        // Thông báo cho entity đang dùng Combat biết rằng vừa nhận dame
        // → Player subscribe event này để chuyển sang HurtState
        OnDamaged?.Invoke();
    }

    public void Die()
    {
        OnDie?.Invoke();
    }

    public void Knockback(Vector2 angle, float strength, int direction)
    {
        core.Movement.SetVelocity(strength, angle, direction);
        core.Movement.CanSetVelocity = false;
        isKnokbackActive = true;
        knokbackStartTime = Time.time;
    }

    private void CheckKnokback()
    {
        if (isKnokbackActive && core.Movement.CurrentVelocity.y <= 0.01f && core.CollisionSenses.Ground)
        {
            isKnokbackActive = false;
            core.Movement.CanSetVelocity = true;
            
            // tránh việc bị đẩy lùi quá xa
            core.Movement.SetVelocityZero();
        }
    }
}
