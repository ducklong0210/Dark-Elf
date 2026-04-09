using System;
using UnityEngine;

public class Combat : CoreComponent,IDamageable ,IKnockbackable
{
    private bool isKnokbackActive;
    private float knokbackStartTime;

    public void LogicUpdate()
    {
        CheckKnokback();
    }

    public void Damage(float damage)
    {
        Debug.Log(core.transform.parent.name+ " Damaged");
    }

    public void Die()
    {
        
    }

    public void Knockback(Vector2 angle, float strength, int direction)
    {
        core.Movement.SetVelocity(strength,angle,direction);
        core.Movement.CanSetVelocity = false;
        isKnokbackActive = true;
        knokbackStartTime = Time.time;
    }
    
    private void CheckKnokback()
    {
        if(isKnokbackActive && core.Movement.CurrentVelocity.y <= 0.01f && core.CollisionSenses.Ground)
        {
            isKnokbackActive = false;
            core.Movement.CanSetVelocity = true;
        }
    }
}
