using System;
using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [SerializeField] private float doNay = 10f;
    private Animator anim;

    private float lastTriggerTime;
    private float triggerCooldown = 0.1f; // thời gian giãn cách giữa các lần nẩy để tránh bị nhân đôi lực đẩy

    void Start()
    {
        anim = GetComponent<Animator>();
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
                // xóa hết vận tốc trục y để nhảy lên có độ cao đồng đều
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * doNay, ForceMode2D.Impulse);
            }
        }
    }
}