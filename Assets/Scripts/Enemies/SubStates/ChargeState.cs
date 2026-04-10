using UnityEngine;

public class ChargeState : EnemyState
{
    public D_ChargeState stateData;

    public ChargeState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_ChargeState stateData) :
        base(enemy, enemyStateMachine, animBoolName)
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

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }
}