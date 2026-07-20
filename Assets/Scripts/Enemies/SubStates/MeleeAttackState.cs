using UnityEngine;

public class MeleeAttackState : AttackState
{
    protected D_MeleeAttackState stateData;

    // khởi tạo state
    public MeleeAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        Transform attackPosition, D_MeleeAttackState stateData) : base(enemy, enemyStateMachine, animBoolName,
        attackPosition)
    {
        this.stateData = stateData;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        attackCoolDown = stateData.attackCoolDown;
    }

    public override void FinishAttack()
    {
        base.FinishAttack();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void TriggerAttack()
    {
        base.TriggerAttack();
        // tạo vòng tròn xung quanh quái để check player
        Collider2D[] detecedObjects = 
            Physics2D.OverlapCircleAll(attackPosition.position, stateData.attackRadius, stateData.whatIsPlayer);
        // duyệt qua các object bị va chạm
        foreach (Collider2D obj in detecedObjects)
        {
            // nếu object có component IDamageable thì gây sát thương
            IDamageable damage = obj.GetComponent<IDamageable>();
            if (damage != null)
            {
                damage.Damage(stateData.attackDame);
            }

            IKnockbackable knockback = obj.GetComponent<IKnockbackable>();
            // nếu object có component IKnockbackable thì đẩy lùi
            if (knockback != null)
            {
                knockback.Knockback(stateData.knocknackAngle, stateData.knockbackStrength,
                    core.Movement.FacingDirection);
            }
        }
    }
}