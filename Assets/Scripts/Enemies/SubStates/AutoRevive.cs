// using System.Collections;
// using UnityEngine;
//
// public class AutoRevive : MonoBehaviour
// {
//     public GameObject enemy;
//     private Enemy parentEnemy;
//     public static AutoRevive instance;
//     private SpriteRenderer sr;
//     private Collider2D col;
//     void Awake()
//     {
//         if (instance == null)
//         {
//             instance = this;
//         }
//     }
//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
//         parentEnemy = GetComponent<Enemy>();
//         sr = GetComponent<SpriteRenderer>(); // Lấy component hình ảnh
//         col = GetComponent<Collider2D>();    // Lấy component va chạm
//     }
//
//     public void Revive()
//     {
//         StartCoroutine(AutoRevived());
//     }
//     
//     IEnumerator AutoRevived()
//     {
//         // gameObject.SetActive(false);
//         // yield return new WaitForSeconds(parentEnemy.enemyData.reviveTime);
//         // transform.position = parentEnemy.startPos;
//         //
//         // gameObject.SetActive(true);
//         if (sr != null) sr.enabled = false;
//         if (col != null) col.enabled = false;
//
//         Debug.Log("Quái đang chờ hồi sinh...");
//         yield return new WaitForSeconds(parentEnemy.enemyData.reviveTime);
//         
//         // 2. Đưa về vị trí ban đầu
//         transform.position = parentEnemy.startPos;
//         transform.rotation = Quaternion.identity;
//         // 3. QUAN TRỌNG: Reset máu và đưa quái về trạng thái Idle
//         parentEnemy.currentHealth = parentEnemy.enemyData.maxHealth;
//         if (parentEnemy.enemyStateMachine != null && parentEnemy.enemyIdleState != null)
//         {
//             parentEnemy.enemyStateMachine.ChangeState(parentEnemy.enemyMoveState);
//         }
//         
//         // 4. Hiện lại hình ảnh và bật lại va chạm
//         if (sr != null) sr.enabled = true;
//         if (col != null) col.enabled = true;
//         Debug.Log("Hồi sinh tại vị trí: " + transform.position);
//         
//     }
//     // public void AutoRevived()
//     // {
//     //     Instantiate(enemy, Enemy.instance.startPos, Quaternion.identity);
//     // }
//     
// }






using System.Collections;
using UnityEngine;

public class AutoRevive : MonoBehaviour
{
    private Enemy parentEnemy;

    private SpriteRenderer sr;
    private Collider2D[] cols;
    private Rigidbody2D rb;

    private void Start()
    {
        parentEnemy = GetComponent<Enemy>();

        sr = GetComponent<SpriteRenderer>();
        cols = GetComponents<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Revive()
    {
        StartCoroutine(AutoRevived());
    }

    IEnumerator AutoRevived()
    {
        yield return new WaitForSeconds(1f);
        
        // ẩn quái 
        if (sr != null) sr.enabled = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        Debug.Log("Enemy waiting revive...");
        yield return new WaitForSeconds(parentEnemy.enemyData.reviveTime);
        // khởi tạo lại vị trí ban đầu và hp
        transform.position = parentEnemy.startPos;
        parentEnemy.currentHealth = parentEnemy.enemyData.maxHealth;

        // hiển thị lại enemy
        if (rb != null) rb.simulated = true;
        if (sr != null) sr.enabled = true;

        // khởi chạy lại cái fsm
        if (parentEnemy.enemyStateMachine != null)
        {
            if (parentEnemy.core != null && parentEnemy.core.Movement.FacingDirection == -1)
            {
                parentEnemy.core.Movement.Flip(); 
            }
            parentEnemy.enemyStateMachine.ChangeState(parentEnemy.enemyIdleState);
        }

        Debug.Log("Enemy revived!");
    }
}