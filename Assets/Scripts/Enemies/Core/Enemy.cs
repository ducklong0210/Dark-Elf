using System;
using UnityEngine;

// IDamageable: để AggressiveWeapon (weapon của Player) có thể tìm thấy Enemy qua GetComponentInParent<IDamageable>()
public class Enemy : MonoBehaviour, IDamageable
{
    [Header("State Machine")] 
    public EnemyStateMachine enemyStateMachine { get; private set; }
    public AnimationToStateMachine animationToStateMachine { get; private set; }
    [Header("Core")] 
    public Core Core { get; private set; }
    public D_Enemy enemyData;
    [Header("Components")] 
    public Animator anim { get; private set; }
    public IdleState enemyIdleState { get; set; }
    public MoveState enemyMoveState { get; set; }
    // public AttackState enemyAttackState { get;  set; }
    // public HurtState enemyHurtState { get; set; }    
    
    public Vector3 startPos; // vị trí ban đầu
    public float currentHealth; // máu hn tại
    
    [SerializeField]
    private Transform wallCheck; // kiểm tra quái có chạm tường k
    [SerializeField]
    private Transform ledgeCheck; // kiểm tra dưới chân có vực k 
    [SerializeField]
    private Transform playerCheck; // tìm player
    [SerializeField]
    private Transform groundCheck; // kiểm tra mặt đất
    
    
    public virtual void Awake()
    {
        startPos = transform.position; // vịtrisis ban dau
        
        anim = GetComponent<Animator>(); 
        animationToStateMachine = GetComponent<AnimationToStateMachine>();
        Core = GetComponentInChildren<Core>();
        enemyStateMachine = new EnemyStateMachine();
        
    }
    protected virtual void Start()
    {
        currentHealth = enemyData.maxHealth;
        if (enemyIdleState != null)
            enemyStateMachine.Initialize(enemyIdleState);
    }
    protected virtual void Update()
    {
        Core.LogicUpdate();
        enemyStateMachine.CurrentState.Update();
        Debug.Log("Current State: " + enemyStateMachine.CurrentState);
        anim.SetFloat("yVelocity", Core.Movement.CurrentVelocity.y);
        
    }
    protected virtual void FixedUpdate()
    {
        enemyStateMachine.CurrentState.FixedUpdate();
    }
    
    // Trừ máu → trigger animation hurt → nếu hết máu thì gọi Die()
    public void Damage(float damageAmount)
    {
        currentHealth -= damageAmount;
        anim.SetTrigger("isHurt");
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //  Implement IDamageable.Die() — trigger animation chết và xoá Enemy sau 1 giây
    public void Die()
    {
        anim.SetTrigger("isDeath");
        Destroy(gameObject, 1f);
    }
    public virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(new Vector3(startPos.x + 5f, startPos.y, startPos.z), 0.2f);
        Gizmos.DrawWireSphere(new Vector3(startPos.x - 5f, startPos.y, startPos.z), 0.2f);
        
        if(Core != null)
        {
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + (Vector3)(Vector2.right * Core.Movement.FacingDirection * enemyData.wallCheckDistance));
            Gizmos.DrawLine(ledgeCheck.position, ledgeCheck.position + (Vector3)(Vector2.down * enemyData.ledgeCheckDistance));

            Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * enemyData.closeRangeActionDistance), 0.2f);
            Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * enemyData.minAgroDistance), 0.2f);
            Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * enemyData.maxAgroDistance), 0.2f);
        }       
    }
    public virtual bool CheckPlayerInMinAgroRange()
    {
        Vector2 direction = Vector2.right * Core.Movement.FacingDirection; 
        return Physics2D.Raycast(playerCheck.position, direction, enemyData.minAgroDistance, enemyData.whatIsPlayer);
    }
    public virtual bool CheckPlayerInMaxAgroRange()
    {
        Vector2 direction = Vector2.right * Core.Movement.FacingDirection;
        return Physics2D.Raycast(playerCheck.position, direction, enemyData.maxAgroDistance, enemyData.whatIsPlayer);
    }

    public virtual bool CheckPlayerInCloseRangeAction()
    {
        Vector2 direction = Vector2.right * Core.Movement.FacingDirection;
        return Physics2D.Raycast(playerCheck.position, direction, enemyData.closeRangeActionDistance, enemyData.whatIsPlayer);
    }
    
}