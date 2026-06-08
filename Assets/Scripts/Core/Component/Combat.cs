using System;
using UnityEngine;

public class Combat : CoreComponent, IDamageable, IKnockbackable
{
    private bool isKnokbackActive;
    private float knokbackStartTime;

    public void Damage(int damage)
    {
        Debug.Log(core.transform.parent.name + " Damaged: " + damage);

        // Nếu Entity này là Player
        var player = core.transform.parent.GetComponent<Player>();
        if (player != null) player.OnTakeDamage(damage);

        // Nếu Entity này là Enemy
        var parentEnemy = core.transform.parent.GetComponent<Enemy>();
        if (parentEnemy != null) parentEnemy.OnTakeDamage(damage); // Gọi thẳng hàm xử lý do bạn tạo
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

    public event Action OnDie;

    public void LogicUpdate()
    {
        CheckKnokback();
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