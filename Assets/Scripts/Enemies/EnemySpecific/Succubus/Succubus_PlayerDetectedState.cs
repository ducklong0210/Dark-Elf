using UnityEngine;

public class Succubus_PlayerDetectedState : PlayerDetectedState
{
   private Succubus succubus;
   
   public Succubus_PlayerDetectedState(Enemy enemy, EnemyStateMachine enemyStateMachine, string animBoolName, D_PlayerDetectedState stateData, Succubus succubus) : base(enemy, enemyStateMachine, animBoolName, stateData)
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
