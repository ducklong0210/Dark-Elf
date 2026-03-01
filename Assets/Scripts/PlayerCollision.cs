using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    
    // Xử lý khi chạm vào đồng xu
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin")) // Thẻ Tag
        {
            Debug.Log("Coin Collision");
            Destroy(collision.gameObject);
        }
    }
}
