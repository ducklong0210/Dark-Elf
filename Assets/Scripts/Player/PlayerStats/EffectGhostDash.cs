using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class EffectGhostDash : MonoBehaviour
{
    public static EffectGhostDash instance;

    public GameObject dashEffect; // prefab bóng mờ
    public Material ghostMaterial; // material bóng mờ
    public float dashDelaySeconds; // Khoảng thời gian trễ giữa mỗi lần sinh ra 1 bóng mờ khi đang lướt


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // Coroutine liên tục sinh ra bóng mờ tại vị trí của người chơi khi đang lướt
    public IEnumerator DashEffectCoroutine()
    {
        float delay = dashDelaySeconds;
        while (true)
        {
            if (dashEffect != null)
            {
                // Khởi tạo bóng mờ tại vị trí hiện tại của nhân vật
                GameObject ghost = Instantiate(dashEffect, transform.position, transform.rotation);
                ghost.transform.localScale = transform.localScale;

                // Tắt Animator của bóng mờ để giữ nguyên tư thế tĩnh (freeze-frame) của player lúc lướt
                Animator ghostAnim = ghost.GetComponent<Animator>();
                if (ghostAnim == null) ghostAnim = ghost.GetComponentInChildren<Animator>();
                if (ghostAnim != null)
                {
                    ghostAnim.enabled = false;
                }

                // Lấy SpriteRenderer của Player và Bóng mờ
                SpriteRenderer playerSR = GetComponent<SpriteRenderer>();
                if (playerSR == null) playerSR = GetComponentInChildren<SpriteRenderer>();

                SpriteRenderer ghostSR = ghost.GetComponent<SpriteRenderer>();
                if (ghostSR == null) ghostSR = ghost.GetComponentInChildren<SpriteRenderer>();

                // Đồng bộ Sprite hình ảnh, hướng quay mặt (flipX) và Material tàn ảnh
                if (playerSR != null && ghostSR != null)
                {
                    ghostSR.sprite = playerSR.sprite;
                    ghostSR.flipX = playerSR.flipX;
                    if (ghostMaterial != null)
                    {
                        ghostSR.material = ghostMaterial;
                    }
                }

                // Thực hiện coroutine làm mờ dần và tự hủy đối tượng bóng mờ( nếu không hủy sẽ tràn bộ nhớ)
                StartCoroutine(FadeGhostCoroutine(ghost, 0.35f));
            }

            yield return new WaitForSeconds(delay);
        }
    }


    // làm mờ bóng của player k phải là cái trắng tinh nữa và tự động hủy đối tượng
    public IEnumerator FadeGhostCoroutine(GameObject ghost, float duration)
    {
        SpriteRenderer sr = ghost.GetComponent<SpriteRenderer>();
        if (sr == null) sr = ghost.GetComponentInChildren<SpriteRenderer>();

        if (sr != null)
        {
            Color startColor = sr.color;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (ghost == null) yield break; // xóa dừng luôn
                elapsed += Time.deltaTime; // thời gian chạy
                //  làm mờ dần độ đục của bóng mờ 
                float alpha = Mathf.Lerp(0.5f, 0f, elapsed / duration);
                sr.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(duration);
        }

        // Tự động xóa bỏ đối tượng bóng mờ khỏi Scene để giải phóng bộ nhớ
        if (ghost != null)
        {
            Destroy(ghost);
        }
    }
}