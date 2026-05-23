using System;
using UnityEngine;

public class MovingPlatforms : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Transform  posA;
    [SerializeField] private Transform  posB;
    private Vector3 targetPos;

    void Start()
    {
        targetPos = posA.transform.position;   
    }

    void Update()
    {
        // Lệnh di chuyển mảnh đất từ vị trí hiện tại đến vị trí target
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            if(targetPos == posA.position) // tới A di chuyển về B
            {
                targetPos = posB.position;
            }
            else
            {
                targetPos = posA.position;
            }
        }
    }

    // thêm player làm con để khi di chuyển player đi theo
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("Player"))
        {
            collision2D.transform.SetParent(transform);
        }
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
