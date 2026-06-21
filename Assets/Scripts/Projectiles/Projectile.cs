using UnityEngine;

// đạn của enemy 
public class Projectile : MonoBehaviour
{
    private float projectileDamage;

    // tốc độ của viên đạn
    private float speed;
    private float travelDistance; // bay thang bao nhiu
    private float xStartPos;

    [SerializeField] private Vector2 knockbackAngle = new Vector2(1, 2); // Góc văng của đạn (tùy chỉnh ở Inspector)
    [SerializeField] private float knockbackStrength = 4f; // Lực đẩy của đạn
    private int facingDirection; // Hướng bay (Quái vật sẽ truyền vào)
    private Rigidbody2D rb;

    [SerializeField] private float gravity;
    [SerializeField] private float damageRadius;

    private bool isGravityActive; // có trọng lực không
    private bool hasHitGround; // chạm đất

    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private LayerMask whatIsPlayer;
    [SerializeField] private Transform damagePosition; // trung tam gay sát thương

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Set up vật lý ngay khi được bắn
        rb.gravityScale = 0.0f;
        rb.linearVelocity = transform.right * this.speed;
        isGravityActive = false;
        hasHitGround = false;
        xStartPos = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        // xoay viên đạn khi bay
        if (!hasHitGround)
        {
            if (isGravityActive)
            {
                float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) *
                              Mathf.Rad2Deg; // tính toán và cho đạn xoay
                transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }
    }

    private void FixedUpdate()
    {
        // tính toán độ rơi cho mũi tên khi chưa chạm đất
        if (!hasHitGround)
        {
            Collider2D damageHit = Physics2D.OverlapCircle(damagePosition.position, damageRadius, whatIsPlayer);
            Collider2D groundHit = Physics2D.OverlapCircle(damagePosition.position, damageRadius, whatIsGround);
            if (damageHit)
            {
                IDamageable damageable = damageHit.transform.root.GetComponentInChildren<IDamageable>();
                damageHit.transform.root.SendMessage("Damage", Mathf.RoundToInt(projectileDamage),
                    SendMessageOptions.DontRequireReceiver);
                if (damageable != null)
                {
                    damageable.Damage(Mathf.RoundToInt(projectileDamage));
                }

                IKnockbackable knockback = damageHit.transform.root.GetComponentInChildren<IKnockbackable>();
                if (knockback != null)
                {
                    knockback.Knockback(knockbackAngle, knockbackStrength, facingDirection);
                }

                Destroy(gameObject);
            }

            if (groundHit)
            {
                hasHitGround = true;
                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
                Destroy(gameObject, 2f);
            }

            if (Mathf.Abs(xStartPos - transform.position.x) >= travelDistance && !isGravityActive)
            {
                isGravityActive = true;
                rb.gravityScale = gravity;
            }
        }
    }

    public void FireProjectile(float speed, float travelDistance, float damage)
    {
        this.speed = speed;
        this.travelDistance = travelDistance;
        this.projectileDamage = damage;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(damagePosition.position, damageRadius);
    }
}