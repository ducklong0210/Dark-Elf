using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Succubus : Enemy
{
    public Succubus_DeadState deadState { get; private set; }
    public Succubus_HurtState hurtState { get; private set; }
    public Succubus_IdleState idleState { get; private set; }
    public Succubus_MoveState moveState { get; private set; }
    public Succubus_PlayerDetectedState playerDetectedState { get; private set; }
    public Succubus_LookForPlayerState lookForPlayerState { get; private set; }
    public Succubus_MeleeAttackState meleeAttackState { get; private set; }
    public Succubus_ChargeState chargeState { get; private set; }
    public AutoRevive autoReviveState { get; private set; }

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
        moveState = new Succubus_MoveState(this, enemyStateMachine, "isRunning", moveStateData, this);
        idleState = new Succubus_IdleState(this, enemyStateMachine, "isIdle", idleStateData, this);
        hurtState = new Succubus_HurtState(this, enemyStateMachine, "isHurt", hurtStateData, this);
        deadState = new Succubus_DeadState(this, enemyStateMachine, "isDeath", deadStateData, this);
        playerDetectedState = new Succubus_PlayerDetectedState(this, enemyStateMachine, "isPlayerDetected",
            playerDetectedStateData, this);
        lookForPlayerState =
            new Succubus_LookForPlayerState(this, enemyStateMachine, "isLookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new Succubus_MeleeAttackState(this, enemyStateMachine, "isMeleeAttacking",
            meleeAttackPosition, meleeAttackStateData, this);
        chargeState = new Succubus_ChargeState(this, enemyStateMachine, "isCharge", chargeStateData, this);
        autoReviveState = GetComponent<AutoRevive>();
        base.enemyIdleState = this.idleState;
        base.enemyMoveState = this.moveState;
        base.enemyHurtState = this.hurtState;
        base.enemyDeadState = this.deadState;
    }

    public override void Start()
    {
        enemyStateMachine.Initialize(moveState);
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(meleeAttackPosition.position, meleeAttackStateData.attackRadius);
    }
}