using System;
using UnityEngine;

public class JumpPad : MonoBehaviour
{ 
    [SerializeField] private float doNay = 10f;
    private Animator anim;
    
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    
    private void OnTriggerEnter2D(Collider2D collision2D)
    {
        if (collision2D.CompareTag("Player"))
        {
            Rigidbody2D rb = collision2D.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                anim.SetTrigger("isSpring");
                // xóa hết cái vận tốc trục x để nhảy lên mượt mà
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * doNay, ForceMode2D.Impulse);
            }
        }
    }
}
