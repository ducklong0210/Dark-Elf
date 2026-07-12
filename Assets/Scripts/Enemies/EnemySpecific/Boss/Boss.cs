using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : Enemy
{
    public Boss_DeadState deadState { get; private set; }
    public Boss_HurtState hurtState { get; private set; }
    public Boss_IdleState idleState { get; private set; }
    public Boss_MoveState moveState { get; private set; }
    public Boss_PlayerDectecedState playerDetectedState { get; private set; }
    public Boss_LookForPlayerState lookForPlayerState { get; private set; }
    public Boss_MeleeAttackState meleeAttackState { get; private set; }
    public Boss_ChargeState chargeState { get; private set; }
    public Boss_RangedAttackState rangedAttackState { get; private set; }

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
        moveState = new Boss_MoveState(this, enemyStateMachine, "isRunning", moveStateData, this);
        idleState = new Boss_IdleState(this, enemyStateMachine, "isIdle", idleStateData, this);
        hurtState = new Boss_HurtState(this, enemyStateMachine, "isHurt", hurtStateData, this);
        deadState = new Boss_DeadState(this, enemyStateMachine, "isDeath", deadStateData, this);
        playerDetectedState = new Boss_PlayerDectecedState(this, enemyStateMachine, "isPlayerDetected",
            playerDetectedStateData, this);
        lookForPlayerState =
            new Boss_LookForPlayerState(this, enemyStateMachine, "isLookForPlayer", lookForPlayerStateData,
                this);
        meleeAttackState = new Boss_MeleeAttackState(this, enemyStateMachine, "isMeleeAttacking",
            meleeAttackPosition, meleeAttackStateData, this);
        chargeState = new Boss_ChargeState(this, enemyStateMachine, "isCharge", chargeStateData, this);
        rangedAttackState = new Boss_RangedAttackState(this, enemyStateMachine, "isRangedAttack",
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

    public override bool CheckPlayerInMinAgroRange()
    {
        var direction = Vector2.right * core.Movement.FacingDirection;
        var hit = Physics2D.Raycast(playerCheck.position, direction, enemyData.minAgroDistance, enemyData.whatIsPlayer);
        if (hit) return true;

        var oppositeDirection = -direction;
        var hitOpposite = Physics2D.Raycast(playerCheck.position, oppositeDirection, enemyData.minAgroDistance,
            enemyData.whatIsPlayer);
        if (hitOpposite)
        {
            core.Movement.Flip();
            return true;
        }

        return false;
    }

    public override bool CheckPlayerInMaxAgroRange()
    {
        var direction = Vector2.right * core.Movement.FacingDirection;
        var hit = Physics2D.Raycast(playerCheck.position, direction, enemyData.maxAgroDistance, enemyData.whatIsPlayer);
        if (hit) return true;

        var oppositeDirection = -direction;
        var hitOpposite = Physics2D.Raycast(playerCheck.position, oppositeDirection, enemyData.maxAgroDistance,
            enemyData.whatIsPlayer);
        if (hitOpposite)
        {
            core.Movement.Flip();
            return true;
        }

        return false;
    }

    public override bool CheckPlayerInCloseRangeAction()
    {
        var direction = Vector2.right * core.Movement.FacingDirection;
        var hit = Physics2D.Raycast(playerCheck.position, direction, enemyData.closeRangeActionDistance,
            enemyData.whatIsPlayer);
        if (hit) return true;

        var oppositeDirection = -direction;
        var hitOpposite = Physics2D.Raycast(playerCheck.position, oppositeDirection, enemyData.closeRangeActionDistance,
            enemyData.whatIsPlayer);
        if (hitOpposite)
        {
            core.Movement.Flip();
            return true;
        }

        return false;
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(meleeAttackPosition.position, meleeAttackStateData.attackRadius);
    }
}