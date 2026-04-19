using UnityEngine;

public class Succubus_MoveState : MoveState
{
    private Succubus succubus;
    
    public Succubus_MoveState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_MoveState stateData, Succubus succubus) : base(enemy, enemyStateMachine, animBoolName, stateData)
    {
        this.succubus = succubus;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        if (enemy.CheckPlayerInMinAgroRange())
        {
            enemyStateMachine.ChangeState(succubus.playerDetectedState);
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
}
