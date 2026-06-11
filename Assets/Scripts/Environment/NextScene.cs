using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [Tooltip("ID của Spawn Point cần đến ở map tiếp theo")]
    [SerializeField] private string targetSpawnPointID;

    private bool hasTriggered = false;

    // chạm vào đổi qua scene mới hoặc quay lại scene
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;

        if (collision.CompareTag("Player"))
        {
            hasTriggered = true;

            // Lưu dữ liệu chỉ số (HP, MP, Coins) của người chơi vào bộ nhớ tạm trước khi chuyển scene
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                player.SaveDataPlayerInMemory();
            }

            // Thiết lập Spawn Point mục tiêu cho scene tiếp theo
            if (LevelManager.instance != null)
            {
                LevelManager.instance.targetSpawnPointID = targetSpawnPointID;
                LevelManager.instance.LoadScene(sceneName);
            }
            else
            {
                SceneManager.LoadScene(sceneName);
            }
        }
    }
}