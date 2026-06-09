using UnityEngine;

public class HellKnight_MeleeAttackState : MeleeAttackState
{
    private HellKnight hellKnight;

    public HellKnight_MeleeAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName,
        Transform attackPosition, D_MeleeAttackState stateData, HellKnight hellKnight)
        : base(enemy, enemyStateMachine, animBoolName, attackPosition, stateData)
    {
        this.hellKnight = hellKnight;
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
                enemyStateMachine.ChangeState(hellKnight.playerDetectedState);
                return;
            }

            if (isPlayerIsMinAgroRange)
            {
                enemyStateMachine.ChangeState(hellKnight.playerDetectedState);
            }
            else
            {
                enemyStateMachine.ChangeState(hellKnight.moveState);
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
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
