// NextScene: Cổng chuyển cảnh và điều hướng các nút bấm Replay, Next Level, Home tại màn hình kết quả

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextScene : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private string targetSpawnPointID;

    [SerializeField] private string sceneNameMap;
    [SerializeField] private string targetSpawnPointIDMap;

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
                if (MapManager.instance.playerCurrentScore >= 1)
                {
                    MapManager.instance.OnLevelComplete(sceneName, targetSpawnPointID);
                }
                else if (MapManager.instance.playerCurrentScore == 0)
                {
                    MapManager.instance.OnReload(sceneNameMap, targetSpawnPointIDMap);
                }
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

    // Sự kiện khi click nút chuyển tiếp sang màn chơi mới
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

    // Sự kiện khi click nút chơi lại màn chơi hiện tại (reset tọa độ về 0)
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