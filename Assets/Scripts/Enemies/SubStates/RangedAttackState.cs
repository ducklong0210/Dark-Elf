using UnityEngine;

public class RangedAttackState : AttackState
{

    protected D_MeleeAttackState stateData;

    public RangedAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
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
        
    }
}
