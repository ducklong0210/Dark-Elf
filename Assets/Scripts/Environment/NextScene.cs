using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
    [SerializeField] private string sceneName;

    [Tooltip("ID của Spawn Point cần đến ở map tiếp theo")] [SerializeField]
    private string targetSpawnPointID;

    private bool hasTriggered = false;

    // chạm vào đổi qua scene mới hoặc quay lại scene
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;

        if (collision.CompareTag("Player"))
        {
            hasTriggered = true;

            // Lưu dữ liệu 
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                player.SaveDataPlayerInMemory();
            }

            // Thiết lập Spawn Point mục tiêu và hiển thị bảng tổng kết thông qua MapManager
            if (MapManager.instance != null)
            {
                MapManager.instance.OnLevelComplete(sceneName, targetSpawnPointID);
            }
            else
            {
                // Fallback chuyển cảnh ngay lập tức nếu trong scene không có MapManager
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
        
    //Load map level
    public void OnClicktoMap()
    {
        // Lưu dữ liệu 
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            player.SaveDataPlayerInMemory();
        }

        // Thiết lập Spawn Point mục tiêu và hiển thị bảng tổng kết thông qua MapManager
        if (MapManager.instance != null)
        {
            MapManager.instance.OnLevelComplete(sceneName, targetSpawnPointID);
        }
        else
        {
            // Fallback chuyển cảnh ngay lập tức nếu trong scene không có MapManager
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

    public void OnClickNextScene()
    {
        Time.timeScale = 1f;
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

    public void OnClickReplayScene()
    {
        Time.timeScale = 1f;
        // lấy vị trí của player khi xuất hiện tại map để replay lại
        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            SaveManager.instance.currentPlayerData.x = 0;
            SaveManager.instance.currentPlayerData.y = 0;
        }

        // khởi tạo scene hiện tại và load lại scene đó
        string currentScene = SceneManager.GetActiveScene().name;
        if (LevelManager.instance != null)
        {
            LevelManager.instance.LoadScene(currentScene);
        }
        else
        {
            SceneManager.LoadScene(currentScene);
        }
    }

    public void OnClickHomeGame()
    {
        GameManager.instance.ReturnToMainMenu();
    }
}