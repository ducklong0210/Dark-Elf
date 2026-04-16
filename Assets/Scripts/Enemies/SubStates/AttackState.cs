using UnityEngine;

public class AttackState : EnemyState
{
    protected Transform attackPosition;
    protected bool isAnimationFinished; // kiểm tra xem animation đã kết thúc chưa
    protected bool isPlayerIsMinAgroRange; // kiểm tra xem player có nằm trong tầm đánh không
    public AttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,Transform attackPosition) : base(enemy, enemyStateMachine,animBoolName)
    {
        this.attackPosition = attackPosition;
    }
    
    public override void Enter()
    {
        base.Enter();

        enemy.animationToStateMachine.attackState = this;
        isAnimationFinished = false;
        core.Movement.SetVelocityX(0f);
    }

    public override void Exit()
    {
        base.Exit();
    }
    
    public override void Update()
    {
        base.Update();
        
        core.Movement.SetVelocityX(0f);
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        isPlayerIsMinAgroRange = enemy.CheckPlayerInMinAgroRange();
        
    }
    
    public virtual void TriggerAttack()
    {
        
    }

    public virtual void FinishAttack()
    {
        isAnimationFinished = true;
    }
    
}
