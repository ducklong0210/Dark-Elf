using UnityEngine;

public class Devil : Enemy
{
    
    public Devil_DeadState deadState { get; private set; }
    public Devil_MeleeAttackState meleeAttackState { get; private set; }
    public Devil_ChargeState chargeState { get; private set; }
    public Devil_HurtState hurtState{ get; private set; }
    public Devil_IdleState idleState{ get; private set; }
    public Devil_LookForPlayerState lookForPlayerState{ get; private set; }
    public Devil_MoveState moveState{get; private set;}
    public Devil_PlayerDectectedState playerDetectedState{get; private set;}
    
    [SerializeField] private D_ChargeState chargeStateData;
    [SerializeField] private D_DeadState deadStateData;
    [SerializeField] private D_HurtState hurtStateData;
    [SerializeField] private D_IdleState idleStateData;
    [SerializeField] private D_MoveState moveStateData;
    [SerializeField] private D_LookForPlayerState lookForPlayerStateData;
    [SerializeField] private D_PlayerDetectedState playerDetectedStateData;

    [SerializeField] private D_MeleeAttackState meleeAttackStateData;

    [SerializeField] private Transform meleeAttackPosition;

    public override void Awake()
    {
        base.Awake();
        moveState = new Devil_MoveState(this, enemyStateMachine, "isRunning", moveStateData, this);
        idleState = new Devil_IdleState(this, enemyStateMachine, "isIdle", idleStateData, this);
        hurtState = new Devil_HurtState(this, enemyStateMachine, "isHurt", hurtStateData, this);
        deadState = new Devil_DeadState(this, enemyStateMachine, "isDeath", deadStateData, this);
        playerDetectedState = new Devil_PlayerDectectedState(this, enemyStateMachine, "isPlayerDetected",
            playerDetectedStateData, this);
        lookForPlayerState =
            new Devil_LookForPlayerState(this, enemyStateMachine, "isLookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new Devil_MeleeAttackState(this, enemyStateMachine, "isMeleeAttacking",
            meleeAttackPosition, meleeAttackStateData, this);
        chargeState = new Devil_ChargeState(this, enemyStateMachine, "isCharge", chargeStateData, this);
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
