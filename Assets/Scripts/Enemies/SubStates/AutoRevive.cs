// using System.Collections;
// using UnityEngine;
//  loại bỏ class này vì k dùng
// public class AutoRevive : MonoBehaviour
// {
//     private Collider2D[] cols;
//     private Enemy parentEnemy;
//     private Rigidbody2D rb;
//
//     private SpriteRenderer sr;
//
//     private void Start()
//     {
//         parentEnemy = GetComponent<Enemy>();
//
//         sr = GetComponent<SpriteRenderer>();
//         cols = GetComponents<Collider2D>();
//         rb = GetComponent<Rigidbody2D>();
//     }
//
//     public void Revive()
//     {
//         StartCoroutine(AutoRevived());
//     }
//
//     private IEnumerator AutoRevived()
//     {
//         yield return new WaitForSeconds(1f);
//
//         // ẩn quái và tắt collider
//         if (sr != null) sr.enabled = false;
//         foreach (var col in cols)
//             if (col != null)
//                 col.enabled = false;
//         if (rb != null)
//         {
//             rb.linearVelocity = Vector2.zero;
//             rb.simulated = false;
//         }
//
//         Debug.Log("Enemy waiting revive...");
//         yield return new WaitForSeconds(parentEnemy.enemyData.reviveTime);
//
//         // khởi tạo lại vị trí ban đầu và hp (dùng maxHealth riêng từng con quái từ Inspector)
//         transform.position = parentEnemy.startPos;
//         parentEnemy.currentHealth = parentEnemy.MaxHealth;
//
//         // Reset animator để quái xuất hiện đứng thẳng ngay lập tức (không có animation nằm → đứng dậy)
//         if (parentEnemy.anim != null)
//         {
//             parentEnemy.anim.Rebind();
//             parentEnemy.anim.Update(0f);
//         }
//
//         // khởi chạy lại cái fsm
//         if (parentEnemy.enemyStateMachine != null)
//         {
//             if (parentEnemy.core != null && parentEnemy.core.Movement.FacingDirection == -1)
//                 parentEnemy.core.Movement.Flip();
//             parentEnemy.enemyStateMachine.Initialize(parentEnemy.enemyIdleState);
//         }
//
//         // hiển thị lại enemy và bật collider
//         if (rb != null) rb.simulated = true;
//         foreach (var col in cols)
//             if (col != null)
//                 col.enabled = true;
//         if (sr != null) sr.enabled = true;
//
//         Debug.Log($"Enemy revived with {parentEnemy.currentHealth} HP!");
//     }
// }

