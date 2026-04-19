using UnityEngine;

public class MeleeAttackState : AttackState
{

    protected D_MeleeAttackState stateData;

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
        
        Collider2D[] detecedObjects = Physics2D.OverlapCircleAll(attackPosition.position,stateData.attackRadius, stateData.whatIsPlayer );
        foreach (Collider2D obj in detecedObjects)
        {
            // Tìm từ root → children vì Combat.cs (IDamageable/IKnockbackable)
            // nằm trên Core child GO, không phải trên root GO chứa Collider2D
            Transform root = obj.transform.root;

            IDamageable damage = root.GetComponentInChildren<IDamageable>();
            if (damage != null)
            {
              damage.Damage(stateData.attackDame);
            }
            IKnockbackable knockback = root.GetComponentInChildren<IKnockbackable>();

            if (knockback != null)
            {
                knockback.Knockback(stateData.knocknackAngle,stateData.knockbackStrength,core.Movement.FacingDirection);
            }
        }
    }
}
