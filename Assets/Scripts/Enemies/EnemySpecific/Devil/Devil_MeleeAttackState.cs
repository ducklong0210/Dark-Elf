using UnityEngine;

public class Devil_MeleeAttackState : MeleeAttackState
{
    private Devil devil;

    public Devil_MeleeAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        Transform attackPosition, D_MeleeAttackState stateData, Devil devil) : base(enemy, enemyStateMachine,
        animBoolName, attackPosition, stateData)
    {
        this.devil = devil;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        if (isAnimationFinished)
        {
            if (Time.time < lastTimeAttack + attackCoolDown)
            {
                enemyStateMachine.ChangeState(devil.playerDetectedState);
                return;
            }

            if (isPlayerIsMinAgroRange)
            {
                enemyStateMachine.ChangeState(devil.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(devil.moveState);
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void FinishAttack()
    {
        base.FinishAttack();
    }

    public override void TriggerAttack()
    {
        base.TriggerAttack();
    }
}