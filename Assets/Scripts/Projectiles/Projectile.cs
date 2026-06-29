// Projectile: Mũi tên hoặc đạn bắn ra bởi quái vật, bay theo quỹ đạo vật lý và gây sát thương cho Player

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
        // Chỉ xử lý chuyển động và va chạm nếu đạn chưa cắm xuống đất
        if (!hasHitGround)
        {
            // 1. Quét vùng va chạm xung quanh đầu mũi tên xem có trúng Player hoặc chạm Đất (Ground) không
            Collider2D damageHit = Physics2D.OverlapCircle(damagePosition.position, damageRadius, whatIsPlayer);
            Collider2D groundHit = Physics2D.OverlapCircle(damagePosition.position, damageRadius, whatIsGround);

            // 2. Nếu trúng Player
            if (damageHit)
            {
                // Tìm kiếm interface IDamageable để áp dụng trừ máu
                IDamageable damageable = damageHit.transform.root.GetComponentInChildren<IDamageable>();
                damageHit.transform.root.SendMessage("Damage", Mathf.RoundToInt(projectileDamage),
                    SendMessageOptions.DontRequireReceiver);
                if (damageable != null)
                {
                    damageable.Damage(Mathf.RoundToInt(projectileDamage));
                }

                // Tìm kiếm interface IKnockbackable để áp dụng lực đẩy lùi Player
                IKnockbackable knockback = damageHit.transform.root.GetComponentInChildren<IKnockbackable>();
                if (knockback != null)
                {
                    knockback.Knockback(knockbackAngle, knockbackStrength, facingDirection);
                }

                // Hủy viên đạn ngay lập tức sau khi trúng đích
                Destroy(gameObject);
            }

            // 3. Nếu chạm Đất (Găm vào tường/sàn)
            if (groundHit)
            {
                hasHitGround = true; // Đánh dấu đã chạm đất
                rb.gravityScale = 0f; // Tắt trọng lực
                rb.linearVelocity = Vector2.zero; // Triệt tiêu toàn bộ vận tốc bay
                Destroy(gameObject, 2f); // Hủy mũi tên sau 2 giây găm trên tường
            }

            // 4. Nếu đạn bay vượt quá cự ly bay thẳng tối đa (travelDistance) mà chưa chạm gì, kích hoạt trọng lực rơi tự do (đạn rơi cầu vồng)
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