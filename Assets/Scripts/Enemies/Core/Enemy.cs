using System;
using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("State Machine")] 
    public EnemyStateMachine enemyStateMachine { get; private set; }
    public AnimationToStateMachine animationToStateMachine { get; private set; }
    [Header("Core")] 
    public Core core { get; private set; }
    public D_Enemy enemyData;
    [Header("Components")] 
    public Animator anim { get; private set; }
    public IdleState enemyIdleState { get; set; }
    public MoveState enemyMoveState { get; set; }
    public HurtState enemyHurtState { get; set; }  // subclass gán vào đây
    public DeadState enemyDeadState { get; set; }  // subclass gán vào đây
    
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
    [SerializeField]private GameObject damepopup; 
    [SerializeField] private float popupHeight = 1.5f;
    public virtual void Awake()
    {
        startPos = transform.position; // vịtrisis ban dau
        
        anim = GetComponent<Animator>(); 
        animationToStateMachine = GetComponent<AnimationToStateMachine>();
        core = GetComponentInChildren<Core>();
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
        core.LogicUpdate();
        enemyStateMachine.CurrentState.Update();
        anim.SetFloat("yVelocity", core.Movement.CurrentVelocity.y);
        
    }
    protected virtual void FixedUpdate()
    {
        enemyStateMachine.CurrentState.FixedUpdate();
    }

    public void OnTakeDamage(float damageAmount)
    {
        // Phải chắc chắn nếu đã chết thì KHÔNG nhận thêm dame tạo máu âm và kích hoạt lại Hurt
        if (currentHealth <= 0) return;
        
        currentHealth -= damageAmount;
        Debug.Log("gây dame vào quái" + damageAmount);
        if (damepopup != null)
        {
            float randomX = UnityEngine.Random.Range(-0.3f, 0.3f);
            Vector3 spawnPosition = transform.position + new Vector3(randomX, popupHeight, 0);

            // 2. Tạo instance của Prefab hiển thị damage và biến nó thành con của Enemy (thêm tham số transform)
            GameObject damageTextInstance = Instantiate(damepopup, spawnPosition, Quaternion.identity, transform);
            
            // Lấy TextMeshPro component từ instance và gán số damage
            damageTextInstance.GetComponentInChildren<TextMeshProUGUI>().text = damageAmount.ToString();
             
            if (anim != null)
            {
                anim.Play("normalEnemy"); 
            }
        }
        if (currentHealth > 0 && enemyHurtState != null)
        {
           enemyStateMachine.ChangeState(enemyHurtState);
        }
        else 
        {
           enemyStateMachine.ChangeState(enemyDeadState);
        }
    }
    public virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(new Vector3(startPos.x + 5f, startPos.y, startPos.z), 0.2f);
        Gizmos.DrawWireSphere(new Vector3(startPos.x - 5f, startPos.y, startPos.z), 0.2f);
        
        if(core != null)
        {
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + (Vector3)(Vector2.right * core.Movement.FacingDirection * enemyData.wallCheckDistance));
            Gizmos.DrawLine(ledgeCheck.position, ledgeCheck.position + (Vector3)(Vector2.down * enemyData.ledgeCheckDistance));

            Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * enemyData.closeRangeActionDistance), 0.2f);
            Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * enemyData.minAgroDistance), 0.2f);
            Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * enemyData.maxAgroDistance), 0.2f);
        }       
    }
    public virtual bool CheckPlayerInMinAgroRange()
    {
        Vector2 direction = Vector2.right * core.Movement.FacingDirection; 
        return Physics2D.Raycast(playerCheck.position, direction, enemyData.minAgroDistance, enemyData.whatIsPlayer);
    }
    public virtual bool CheckPlayerInMaxAgroRange()
    {
        Vector2 direction = Vector2.right * core.Movement.FacingDirection;
        return Physics2D.Raycast(playerCheck.position, direction, enemyData.maxAgroDistance, enemyData.whatIsPlayer);
    }

    public virtual bool CheckPlayerInCloseRangeAction()
    {
        Vector2 direction = Vector2.right * core.Movement.FacingDirection;
        return Physics2D.Raycast(playerCheck.position, direction, enemyData.closeRangeActionDistance, enemyData.whatIsPlayer);
    }
    
}