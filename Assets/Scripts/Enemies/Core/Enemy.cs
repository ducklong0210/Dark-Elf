using System.Collections;
using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static Enemy instance;
    public D_Enemy enemyData;

    public Vector3 startPos; // vị trí ban đầu

    [Header("Health")] [SerializeField] private float maxHealth = 30f; // máu tối đa - điền riêng cho từng con 

    public float currentHealth; // máu hiện tại
    [SerializeField] private Transform wallCheck; // kiểm tra quái có chạm tường k
    [SerializeField] private Transform ledgeCheck; // kiểm tra dưới chân có vực k 
    [SerializeField] private Transform playerCheck; // tìm player
    [SerializeField] private Transform groundCheck; // kiểm tra mặt đất
    [SerializeField] private GameObject damepopup;
    [SerializeField] private float popupHeight = 1.5f;
    [SerializeField] private GameObject bloodEffect;
    [SerializeField] private GameObject isActiveHp;
    
    [Header("State Machine")] public EnemyStateMachine enemyStateMachine { get; private set; }
    public AnimationToStateMachine animationToStateMachine { get; private set; }
    [Header("Core")] public Core core { get; private set; }
    [Header("Components")] public Animator anim { get; private set; }
    public IdleState enemyIdleState { get; set; }
    public MoveState enemyMoveState { get; set; }
    public HurtState enemyHurtState { get; set; } // subclass gán vào đây
    public DeadState enemyDeadState { get; set; } // subclass gán vào đây
    public float MaxHealth => maxHealth; // để các script khác đọc được

    private EnemyHealth enemyHealth;

    public virtual void Awake()
    {
        isActiveHp.SetActive(true);
        if (instance == null) instance = this;
        startPos = transform.position; // vịtrisis ban dau

        anim = GetComponent<Animator>();
        animationToStateMachine = GetComponent<AnimationToStateMachine>();
        core = GetComponentInChildren<Core>();
        enemyStateMachine = new EnemyStateMachine();
        enemyHealth = GetComponentInChildren<EnemyHealth>(true);
    }

    public virtual void Start()
    {
        // khởi tạo với máu tối đa 
        currentHealth = maxHealth;
        if (enemyIdleState != null)
            enemyStateMachine.Initialize(enemyIdleState);
    }

    public virtual void Update()
    {
        core.LogicUpdate();
        enemyStateMachine.CurrentState.Update();
        anim.SetFloat("yVelocity", core.Movement.CurrentVelocity.y);
    }

    public virtual void FixedUpdate()
    {
        enemyStateMachine.CurrentState.FixedUpdate();
    }


    public virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(new Vector3(startPos.x + 5f, startPos.y, startPos.z), 0.2f);
        Gizmos.DrawWireSphere(new Vector3(startPos.x - 5f, startPos.y, startPos.z), 0.2f);

        if (core != null)
        {
            Gizmos.DrawLine(wallCheck.position,
                wallCheck.position +
                (Vector3)(Vector2.right * core.Movement.FacingDirection * enemyData.wallCheckDistance));
            Gizmos.DrawLine(ledgeCheck.position,
                ledgeCheck.position + (Vector3)(Vector2.down * enemyData.ledgeCheckDistance));

            Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * enemyData.closeRangeActionDistance),
                0.2f);
            Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * enemyData.minAgroDistance), 0.2f);
            Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * enemyData.maxAgroDistance), 0.2f);
        }
    }

    public void OnTakeDamage(int damageAmount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damageAmount;
        GameObject blood = Instantiate(bloodEffect, transform.position, Quaternion.identity);
        blood.SetActive(true);
        if (enemyHealth != null)
        {
            enemyHealth.UpdateHealthBar(currentHealth, maxHealth);
        }
        // tạo popup trên đầu enemy
        var spawnPosition = transform.position + new Vector3(0, popupHeight, 0);
        var popupClone = Instantiate(damepopup, spawnPosition, Quaternion.identity, transform);
        var textOfClone = popupClone.GetComponentInChildren<TMP_Text>();
        if (textOfClone != null) textOfClone.text = "-" + damageAmount;

        if (currentHealth > 0 && enemyHurtState != null)
        {
            enemyStateMachine.ChangeState(enemyHurtState);
        }
        else
        {
            enemyStateMachine.ChangeState(enemyDeadState);
            // Destroy(gameObject, 1f);
            isActiveHp.SetActive(false);
            Wait1s();
            var reviver = GetComponent<AutoRevive>();
            if (reviver != null) reviver.Revive();
        }
    }

    private IEnumerator Wait1s()
    {
        yield return new WaitForSecondsRealtime(1f);
    }

    public virtual bool CheckPlayerInMinAgroRange()
    {
        var direction = Vector2.right * core.Movement.FacingDirection;
        return Physics2D.Raycast(playerCheck.position, direction, enemyData.minAgroDistance, enemyData.whatIsPlayer);
    }

    public virtual bool CheckPlayerInMaxAgroRange()
    {
        var direction = Vector2.right * core.Movement.FacingDirection;
        return Physics2D.Raycast(playerCheck.position, direction, enemyData.maxAgroDistance, enemyData.whatIsPlayer);
    }

    public virtual bool CheckPlayerInCloseRangeAction()
    {
        var direction = Vector2.right * core.Movement.FacingDirection;
        return Physics2D.Raycast(playerCheck.position, direction, enemyData.closeRangeActionDistance,
            enemyData.whatIsPlayer);
    }
}