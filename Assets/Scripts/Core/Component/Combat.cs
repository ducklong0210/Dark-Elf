using System;
using UnityEngine;

public class Combat : CoreComponent, IDamageable, IKnockbackable
{
    private bool isKnokbackActive; // check va chạm khi bị đẩy
    private float knokbackStartTime; // thời gian bắt đầu va chạm
    public event Action OnDie;

    // nhận sát thương
    public void Damage(int damage)
    {
        Debug.Log(core.transform.parent.name + " Damaged: " + damage);

        // Nếu Entity này là Player
        var player = core.transform.parent.GetComponent<Player>();
        if (player != null) player.OnTakeDamage(damage);

        // Nếu Entity này là Enemy
        var parentEnemy = core.transform.parent.GetComponent<Enemy>();
        if (parentEnemy != null) parentEnemy.OnTakeDamage(damage);
    }

    public void Die()
    {
        OnDie?.Invoke();
    }

    // xử lí va chạm với enemy góc bị đẩy đi, độ mạnh khi bị đẩy, hướng bị đẩy
    public void Knockback(Vector2 angle, float strength, int direction)
    {
        core.Movement.SetVelocity(strength, angle, direction);
        core.Movement.CanSetVelocity = false;
        isKnokbackActive = true;
        knokbackStartTime = Time.time;
    }


    public void LogicUpdate()
    {
        CheckKnokback();
    }

    // kiểm tra va cham khi bị đẩy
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