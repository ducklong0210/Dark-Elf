using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HellKnight : Enemy
{
    public HellKnight_DeadState deadState { get; private set; }
    public HellKnight_HurtState hurtState { get; private set; }
    public HellKnight_IdleState idleState { get; private set; }
    public HellKnight_MoveState moveState { get; private set; }
    public HellKnight_PlayerDetectedState playerDetectedState { get; private set; }
    public HellKnight_LookForPlayerState lookForPlayerState { get; private set; }
    public HellKnight_MeleeAttackState meleeAttackState { get; private set; }
    public HellKnight_ChargeState chargeState { get; private set; }

    [SerializeField] private D_IdleState idleStateData;
    [SerializeField] private D_MoveState moveStateData;
    [SerializeField] private D_HurtState hurtStateData;
    [SerializeField] private D_DeadState deadStateData;
    [SerializeField] private D_PlayerDetectedState playerDetectedStateData;
    [SerializeField] private D_LookForPlayerState lookForPlayerStateData;
    [SerializeField] private D_MeleeAttackState meleeAttackStateData;
    [SerializeField] private D_ChargeState chargeStateData;

    [SerializeField] private Transform meleeAttackPosition;

    public override void Awake()
    {
        base.Awake();
        moveState = new HellKnight_MoveState(this, enemyStateMachine, "isRunning", moveStateData, this);
        idleState = new HellKnight_IdleState(this, enemyStateMachine, "isIdle", idleStateData, this);
        hurtState = new HellKnight_HurtState(this, enemyStateMachine, "isHurt", hurtStateData, this);
        deadState = new HellKnight_DeadState(this, enemyStateMachine, "isDeath", deadStateData, this);
        playerDetectedState = new HellKnight_PlayerDetectedState(this, enemyStateMachine, "isPlayerDetected",
            playerDetectedStateData, this);
        lookForPlayerState =
            new HellKnight_LookForPlayerState(this, enemyStateMachine, "isLookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new HellKnight_MeleeAttackState(this, enemyStateMachine, "isMeleeAttacking",
            meleeAttackPosition, meleeAttackStateData, this);
        chargeState = new HellKnight_ChargeState(this, enemyStateMachine, "isCharge", chargeStateData, this);
        base.enemyIdleState = this.idleState;
        base.enemyMoveState = this.moveState;
        base.enemyHurtState = this.hurtState;
        base.enemyDeadState = this.deadState;
    }

    public override void Start()
    {
        currentHealth = MaxHealth;
        enemyStateMachine.Initialize(moveState);
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(meleeAttackPosition.position, meleeAttackStateData.attackRadius);
    }
}
