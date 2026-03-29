using System;
using UnityEngine;

// IDamageable: để AggressiveWeapon (weapon của Player) có thể tìm thấy Enemy qua GetComponentInParent<IDamageable>()
public class Enemy : MonoBehaviour, IDamageable
{
    [Header("State Machine")] 
    public EnemyStateMachine enemyStateMachine;
    public AnimationToStateMachine animationToStateMachine;
    [Header("Core")] 
    public Core core;
    public D_Enemy enemyData;
    public Player player;
    [Header("Components")] 
    public CapsuleCollider2D playerCollider;
    public Animator anim;
    public IdleState enemyIdleState;
    public MoveState enemyMoveState;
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
        core = GetComponentInChildren<Core>();
        enemyStateMachine = new EnemyStateMachine();
        // player = GameObject.FindGameObjectsWithTag("Player")[0].GetComponent<Player>();
        
    }
    protected virtual void Start()
    {
        currentHealth = enemyData.maxHealth;
    }
    protected virtual void Update()
    {
        core.LogicUpdate();
        enemyStateMachine.CurrentState.Update();
        anim.SetFloat("yVelocity", core.Movement.CurrentVelocity.y);
        
    }
    protected virtual void FixedUpdate()
    {
        enemyStateMachine.CurrentState.FixedUpdate();
    }
    
    // ✅ Được gọi từ AggressiveWeapon (weapon của Player) thông qua interface IDamageable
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

    // ✅ Implement IDamageable.Die() — trigger animation chết và xoá Enemy sau 1 giây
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
    }
    public virtual bool CheckPlayerInMinAgroRange()
    {
        return Physics2D.Raycast(playerCheck.position, transform.right, enemyData.minAgroDistance, enemyData.whatIsPlayer);
    }
    public virtual bool CheckPlayerInMaxAgroRange()
    {
        return Physics2D.Raycast(playerCheck.position, transform.right, enemyData.maxAgroDistance, enemyData.whatIsPlayer);
    }

    public virtual bool CheckPlayerInCloseRangeAction()
    {
        return Physics2D.Raycast(playerCheck.position, transform.right, enemyData.closeRangeActionDistance, enemyData.whatIsPlayer);
    }
    
}
