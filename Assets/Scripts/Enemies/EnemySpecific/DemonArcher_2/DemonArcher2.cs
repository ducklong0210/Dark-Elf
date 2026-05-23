using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemonArcher2 : Enemy
{
    public DemonArcher2_DeadState deadState { get; private set; }
    public DemonArcher2_HurtState hurtState { get; private set; }
    public DemonArcher2_IdleState idleState { get; private set; }
    public DemonArcher2_MoveState moveState { get; private set; }
    public DemonArcher2_PlayerDetectedState playerDetectedState { get; private set; }
    public DemonArcher2_LookForPlayerState lookForPlayerState { get; private set; }
    public DemonArcher2_MeleeAttackState meleeAttackState { get; private set; }
    public DemonArcher2_ChargeState chargeState { get; private set; }
    public DemonArcher2_RangedAttackState rangedAttackState { get; private set; }

    [SerializeField] private D_IdleState idleStateData;
    [SerializeField] private D_MoveState moveStateData;
    [SerializeField] private D_RangedAttackState rangedAttackStateData;
    [SerializeField] private D_HurtState hurtStateData;
    [SerializeField] private D_DeadState deadStateData;
    [SerializeField] private D_PlayerDetectedState playerDetectedStateData;
    [SerializeField] private D_LookForPlayerState lookForPlayerStateData;
    [SerializeField] private D_MeleeAttackState meleeAttackStateData;
    [SerializeField] private D_ChargeState chargeStateData;

    [SerializeField] private Transform meleeAttackPosition;
    [SerializeField] private Transform rangedAttackPosition;

    public override void Awake()
    {
        base.Awake();
        moveState = new DemonArcher2_MoveState(this, enemyStateMachine, "isRunning", moveStateData, this);
        idleState = new DemonArcher2_IdleState(this, enemyStateMachine, "isIdle", idleStateData, this);
        hurtState = new DemonArcher2_HurtState(this, enemyStateMachine, "isHurt", hurtStateData, this);
        deadState = new DemonArcher2_DeadState(this, enemyStateMachine, "isDeath", deadStateData, this);
        playerDetectedState = new DemonArcher2_PlayerDetectedState(this, enemyStateMachine, "isPlayerDetected",
            playerDetectedStateData, this);
        lookForPlayerState =
            new DemonArcher2_LookForPlayerState(this, enemyStateMachine, "isLookForPlayer", lookForPlayerStateData,
                this);
        meleeAttackState = new DemonArcher2_MeleeAttackState(this, enemyStateMachine, "isMeleeAttacking",
            meleeAttackPosition, meleeAttackStateData, this);
        chargeState = new DemonArcher2_ChargeState(this, enemyStateMachine, "isCharge", chargeStateData, this);
        rangedAttackState = new DemonArcher2_RangedAttackState(this, enemyStateMachine, "isRangedAttacking",
            rangedAttackPosition, rangedAttackStateData, this);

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