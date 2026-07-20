using UnityEngine;

public class AttackState : EnemyState
{
    public float attackCoolDown = 1f; // delay quái đánh 1 lần
    protected Transform attackPosition;
    public bool isAnimationFinished; // kiểm tra xem animation đã kết thúc chưa
    public bool isPlayerIsMinAgroRange; // kiểm tra xem player có nằm trong tầm đánh không

    public float lastTimeAttack;

    public AttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, Transform attackPosition)
        : base(enemy, enemyStateMachine, animBoolName)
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
        lastTimeAttack = Time.time; // ghi lại thời gian quái đánh xong đợt này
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