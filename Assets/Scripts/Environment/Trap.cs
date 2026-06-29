// Trap: Bẫy gây sát thương theo chu kỳ (damage over time) cho Player khi va chạm

using System.Collections;
using UnityEngine;

public class Trap : MonoBehaviour
{
    [Header("Trap Settings")] [SerializeField]
    private int damagePerTick = 10;

    [SerializeField] private float damageInterval = 0.5f;
    [SerializeField] private bool triggerHurtState = false;

    private Coroutine damageCoroutine;
    private Player targetPlayer;

    //  bẫy đi xuyên qua được
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetPlayer = collision.GetComponent<Player>();
            if (targetPlayer != null && damageCoroutine == null)
            {
                damageCoroutine = StartCoroutine(DamageOverTimeRoutine());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StopDamageRoutine();
        }
    }

    //  bẫy không đi xuyên qua, đứng lên làm sàn để nhảy thoát ra
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            targetPlayer = collision.collider.GetComponent<Player>();
            if (targetPlayer != null && damageCoroutine == null)
            {
                damageCoroutine = StartCoroutine(DamageOverTimeRoutine());
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            StopDamageRoutine();
        }
    }

    private void OnDisable()
    {
        StopDamageRoutine();
    }

    // Đảm bảo dừng coroutine khi bẫy bị tắt/hủy hoặc scene chuyển
    private void StopDamageRoutine()
    {
        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }

        targetPlayer = null;
    }

    // Coroutine gây sát thương liên tục lên người chơi theo chu kỳ nhất định
    private IEnumerator DamageOverTimeRoutine()
    {
        while (targetPlayer != null)
        {
            // Kiểm tra nếu player đã hết máu thì dừng lại
            if (targetPlayer.playerHealth != null && targetPlayer.playerHealth.currentHealthHP <= 0)
            {
                break;
            }

            if (triggerHurtState)
            {
                // nhân vật nhận sát thương
                targetPlayer.OnTakeDamage(damagePerTick);
            }
            else
            {
                // nhân vật nhận sát thương không bị khựng
                if (targetPlayer.playerHealth != null)
                {
                    targetPlayer.playerHealth.TakeDamage(damagePerTick);

                    // // Nếu trừ máu xong mà player hết máu thì kích hoạt trạng thái dead
                    // if (targetPlayer.playerHealth.currentHealthHP <= 0)
                    // {
                    //     targetPlayer.stateMachine.ChangeState(targetPlayer.deathState);
                    //     break;
                    // }
                }
            }

            yield return new WaitForSeconds(damageInterval);
        }

        damageCoroutine = null;
    }
}