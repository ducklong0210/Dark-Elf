using System;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    public static MapManager instance;

    [Header("Quản lý các đối tượng trong map")]
    public List<GameObject> activeStars = new List<GameObject>();

    [Header("Điểm số ")] 
    public int playerCurrentScore = 0; // điểm của player (số sao ăn được)
    public int maxScore = 0; // max điểm (tổng số sao)
    public int collectedCoinsCount = 0; // Số xu thu thập được trong màn chơi

    // Sự kiện khi điểm số thay đổi
    public event Action<int, int> OnScoreChanged;

    // Sự kiện khi người chơi hoàn thành màn
    public event Action<int, int, string, string> OnWinTriggered;

    // Để lưu tạm thông tin chuyển cảnh khi win
    [HideInInspector] public string nextSceneName;
    [HideInInspector] public string nextSpawnPointID;

    // Danh sách lưu trữ các Enemy đã chết để tránh bị xử lý trùng lặp
    private List<GameObject> killedEnemies = new List<GameObject>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Tìm đối tượng và tính tổng điểm
        AutoFindGameObjectsWithTag();
        CalculateMaxScore();
    }

    // Tìm các đối tượng Enemy, Coin và Star trong scene để tự động thêm vào danh sách
    private void AutoFindGameObjectsWithTag()
    {
        // Dọn dẹp các phần tử null nếu có sẵn trong List từ trước
        activeStars.RemoveAll(item => item == null);

        // Quét Star tìm tất cả star có tag thêm vào list
        // GameObject[] stars = GameObject.FindGameObjectsWithTag("Star");
        // foreach (GameObject star in stars)
        // {
        //     if (star != null && !activeStars.Contains(star))
        //     {
        //         activeStars.Add(star);
        //     }
        // }
    }

    /// Tính tổng điểm tối đa trực tiếp từ danh sách sao
    private void CalculateMaxScore()
    {
        // Tổng số sao trên bản đồ (mặc định là 3 nếu không tìm thấy sao nào)
        maxScore = activeStars.Count > 0 ? activeStars.Count : 3;

        playerCurrentScore = 0;
        collectedCoinsCount = 0; // Reset số lượng xu thu thập được

        // Thông báo điểm số ban đầu cho UI
        OnScoreChanged?.Invoke(playerCurrentScore, maxScore);

        Debug.Log(
            $"[MapManager] Đếm thành công: Tổng điểm tối đa (sao) là: {maxScore} (Sao quét được: {activeStars.Count})");
    }

    // Hàm cộng điểm khi người chơi hành động
    public void AddScore(int amount)
    {
        playerCurrentScore += amount;

        // Giới hạn điểm hiện tại
        if (playerCurrentScore > maxScore)
        {
            playerCurrentScore = maxScore;
        }

        // Gọi sự kiện để UI cập nhật
        OnScoreChanged?.Invoke(playerCurrentScore, maxScore);

        Debug.Log($"[MapManager] Điểm hiện tại: {playerCurrentScore} / {maxScore}");
    }

    // Xử lý khi nhặt Coin.
    public void CoinCollected()
    {
        collectedCoinsCount++; // Tăng số lượng xu thu thập
    }

    // Xử lý khi nhặt Star.
    public void StarCollected()
    {
        AddScore(1); // Mỗi ngôi sao ăn được cộng 1 điểm
    }

    // Được gọi bởi NextScene khi người chơi va chạm cổng Win
    public void OnLevelComplete(string nextScene, string spawnPointID)
    {
        nextSceneName = nextScene;
        nextSpawnPointID = spawnPointID;

        // Kích hoạt sự kiện Win để UI hiển thị bảng 3 Sao
        OnWinTriggered?.Invoke(playerCurrentScore, maxScore, nextScene, spawnPointID);

        Debug.Log($"[MapManager] Va chạm cổng Win. Điểm đạt được: {playerCurrentScore}/{maxScore}");
    }
}