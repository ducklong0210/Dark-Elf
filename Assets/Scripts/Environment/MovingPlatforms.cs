// MovingPlatforms: Nền tảng di động tuần hoàn giữa điểm A và điểm B, gắn người chơi làm con khi đứng lên

using System;
using UnityEngine;

public class MovingPlatforms : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Transform posA;
    [SerializeField] private Transform posB;
    private Vector3 targetPos;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            //thêm Rigidbody2D nếu chưa có để kích hoạt di chuyển vật lý mượt mà
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
        }

        //gán vị trí đích ban đầu là điểm A
        targetPos = posA.transform.position;
    }

    void Update()
    {
        // nếu khoảng cách từ nền tảng đến vị trí đích nhỏ hơn 0.1f thì đổi vị trí đích
        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            if (targetPos == posA.position) // tới A di chuyển về B
            {
                targetPos = posB.position;
            }
            else
            {
                targetPos = posA.position;
            }
        }
    }

    void FixedUpdate()
    {
        // Di chuyển bằng Rigidbody2D.MovePosition trong FixedUpdate để đồng bộ với vật lý của Player, tránh giật khựng
        Vector3 newPos = Vector3.MoveTowards(rb.position, targetPos, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);
    }

    // thêm player làm con để khi di chuyển player đi theo
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("Player"))
        {
            // Chỉ làm con nếu Player đứng trên đỉnh nền tảng 
            if (collision2D.contacts.Length > 0 && collision2D.contacts[0].normal.y < -0.7f)
            {
                collision2D.transform.SetParent(transform);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);

            // kích thước Player không bị co giãn 
            // collision.transform.localScale = Vector3.one;

            // đối tượng Player tiếp tục không bị hủy
            DontDestroyOnLoad(collision.gameObject);
        }
    }
}