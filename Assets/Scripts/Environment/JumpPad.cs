// JumpPad: Tấm đệm nảy lò xo đẩy người chơi bay cao lên không trung theo trục Y

using System;
using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [SerializeField] private float doNay = 10f;
    private Animator anim;

    private float lastTriggerTime; // thời gian cuối cùng kích hoạt

    private float triggerCooldown = 0.5f; // Tăng lên 0.5 giây để đảm bảo người chơi đã bay hẳn ra xa trước khi nhận lượt nảy tiếp theo

    private Collider2D solidCollider; // collider vật lý (không phải trigger

    void Start()
    {
        anim = GetComponent<Animator>();

        // Tự động tìm collider vật lý (solid) của JumpPad
        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (var col in colliders)
        {
            if (!col.isTrigger)
            {
                solidCollider = col;
                break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision2D)
    {
        if (collision2D.CompareTag("Player"))
        {
            // Tránh việc nhiều collider của Player chạm vào cùng lúc gây cộng dồn lực đẩy
            if (Time.time < lastTriggerTime + triggerCooldown)
                return;

            lastTriggerTime = Time.time;

            Rigidbody2D rb = collision2D.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                anim.SetTrigger("isSpring");

                // Tạm thời tắt collider vật lý để tránh việc animation co giãn đẩy Player xuyên thấu vật lý (depenetration)
                if (solidCollider != null)
                {
                    solidCollider.enabled = false;
                    Invoke(nameof(EnableSolidCollider),
                        0.5f); // Tăng lên 0.5 giây để tránh bật lại quá sớm khi Player chưa bay khỏi phạm vi tấm nhảy
                }

                // Thay vì dùng AddForce (cộng dồn lực), ta gán trực tiếp vận tốc trục Y để đảm bảo độ cao luôn cố định và không bao giờ bị cộng dồn lực gấp đôi
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, doNay);
            }
        }
    }

    private void EnableSolidCollider()
    {
        if (solidCollider != null)
        {
            solidCollider.enabled = true;
        }
    }
}