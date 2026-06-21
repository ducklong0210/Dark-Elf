using UnityEngine;

public class StarCollision : MonoBehaviour
{
    private AudioManager vfxmusicSource;

    public void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            vfxmusicSource = audioObj.GetComponent<AudioManager>();
        }
    }

    // Xử lý khi chạm vào ngôi sao
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // Thẻ Tag player
        {
            if (vfxmusicSource != null && vfxmusicSource.coinClip != null)
            {
                vfxmusicSource.PlaySFX(vfxmusicSource.coinClip);
            }

            // Gọi MapManager cộng điểm sao
            if (MapManager.instance != null)
            {
                MapManager.instance.StarCollected();
            }

            Debug.Log("Star Collected");
            Destroy(gameObject);
        }
    }
}
