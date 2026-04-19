using System;
using UnityEngine;

public class Combat : CoreComponent, IDamageable, IKnockbackable
{
    private bool isKnokbackActive;
    private float knokbackStartTime;

    // Entity bên ngoài (Player/Enemy) đăng ký vào đây để nhận thông báo khi bị dame
    // → Player.cs sẽ subscribe: core.Combat.OnDamaged += OnTakeDamage
    public event Action<float> OnDamaged;
    public event Action OnDie;


    public void LogicUpdate()
    {
        CheckKnokback();
    }

    public void Damage(float damage)
    {
        Debug.Log(core.transform.parent.name + " Damaged: " + damage);

        // Nếu Entity này là Player
        PlayerHealth playerHealth = core.transform.parent.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.AttackPlayer(damage);
        }

        // Nếu Entity này là Enemy
        Enemy parentEnemy = core.transform.parent.GetComponent<Enemy>();
        if (parentEnemy != null)
        {
            parentEnemy.OnTakeDamage(damage); // Gọi thẳng hàm xử lý do bạn tạo
        }

        // Đã gửi dame trực tiếp, ta sẽ không cần Event OnDamaged?.Invoke() ở đây nữa để tránh trừ đúp.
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
