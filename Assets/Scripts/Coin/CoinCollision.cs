using UnityEngine;

public class CoinCollision : MonoBehaviour
{
    private AudioManager vfxmusicSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Awake()
    {
        vfxmusicSource = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    // Xử lý khi chạm vào đồng xu
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // Thẻ Tag pl
        {
            vfxmusicSource.PlaySFX(vfxmusicSource.coinClip);
            CoinManager.instance.IncrementCoin();
            Debug.Log("Coin Collision");
            Destroy(gameObject);
        }
    }
}