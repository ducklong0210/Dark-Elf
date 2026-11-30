using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapScoreUI : MonoBehaviour
{
    public Image fillImage;

    public GameObject winPanel;
    public GameObject reloadPanel;
    public Image winFillImage;
    public TextMeshProUGUI winTextRatio;
    public TextMeshProUGUI winTextCoin;
    [Header("Sao hoàn thành màn chơi")] public GameObject[] stars;

    public float animationDuration = 1.5f; // thời gian fill

    private void Start()
    {
        // Ẩn bảng win khi bắt đầu game
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        if (reloadPanel != null)
        {
            reloadPanel.SetActive(false);
        }

        // Đăng ký nhận sự kiện từ MapManager
        if (MapManager.instance != null)
        {
            MapManager.instance.OnScoreChanged += UpdateHUD;
            MapManager.instance.OnWinTriggered += ShowWinPanel;

            MapManager.instance.OnReloadTrigger += ShowReloadPanel;
        }
    }

    private void OnDestroy()
    {
        // Hủy đăng ký khi xóa script để tránh leak bộ nhớ
        if (MapManager.instance != null)
        {
            MapManager.instance.OnScoreChanged -= UpdateHUD;
            MapManager.instance.OnWinTriggered -= ShowWinPanel;

            MapManager.instance.OnReloadTrigger -= ShowReloadPanel;
        }
    }

    // Cập nhật giao diện khi điểm thay đổi
    private void UpdateHUD(int currentScore, int maxScore)
    {
        if (fillImage != null)
        {
            float ratio = maxScore > 0 ? (float)currentScore / maxScore : 0f;
            fillImage.fillAmount = ratio;
        }
    }

    // Kích hoạt panel win và chạy hoạt ảnh
    private void ShowWinPanel(int finalScore, int maxScore, string nextScene, string spawnPointID)
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0f;

            if (winTextCoin != null && MapManager.instance != null)
            {
                winTextCoin.text = $"+ {MapManager.instance.collectedCoinsCount}";
            }

            // Chạy Coroutine tăng thanh điểm và mở khóa sao
            StartCoroutine(AnimateWinPanelRoutine(finalScore, maxScore));
        }
    }

    private void ShowReloadPanel(string sceneName, string spawnPointID)
    {
        reloadPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Coroutine chạy thanh fill và active sao theo từng mốc điểm
    private IEnumerator AnimateWinPanelRoutine(int finalScore, int maxScore)
    {
        // Ẩn cả 3 ngôi sao trước khi chạy hoạt ảnh
        foreach (GameObject star in stars)
        {
            if (star != null)
            {
                star.SetActive(false);
            }
        }

        if (winFillImage != null)
        {
            winFillImage.fillAmount = 0f;
        }

        // Chờ một chút trước khi bắt đầu chạy hoạt ảnh (Dùng thời gian thực vì Time.timeScale = 0)
        yield return new WaitForSecondsRealtime(0.2f);

        float elapsed = 0f; // thời gian đã trôi qua
        bool star1Triggered = false;
        bool star2Triggered = false;
        bool star3Triggered = false;
        int lastDisplayedPercent = -1;
        // tính tỉ lệ hoàn thành mục tiêu
        float targetPercent = maxScore > 0 ? (float)finalScore / maxScore : 0f;

        while (elapsed < animationDuration)
        {
            // Dùng thời gian thực
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration; // tỉ lệ phần trăm hoàn thành

            // Tính tỉ lệ fill hiện tại theo khung hình
            float currentRatio = Mathf.Lerp(0f, targetPercent, t);

            if (winFillImage != null)
            {
                winFillImage.fillAmount = currentRatio;
            }

            // Cập nhật số % chạy tăng dần đồng bộ với thanh fill
            if (winTextRatio != null)
            {
                int displayedPercent = Mathf.RoundToInt(currentRatio * 100f);
                if (displayedPercent != lastDisplayedPercent)
                {
                    winTextRatio.text = $"{displayedPercent} %";
                    lastDisplayedPercent = displayedPercent;
                }
            }

            // Kích hoạt active(true) cho từng sao khi cây fill đi qua đúng mốc 
            if (currentRatio >= 0.33f && !star1Triggered && targetPercent >= 0.33f)
            {
                star1Triggered = true;
                if (stars.Length > 0 && stars[0] != null)
                {
                    stars[0].SetActive(true);
                }
            }

            if (currentRatio >= 0.66f && !star2Triggered && targetPercent >= 0.66f)
            {
                star2Triggered = true;
                if (stars.Length > 1 && stars[1] != null)
                {
                    stars[1].SetActive(true);
                }
            }

            if (currentRatio >= 0.99f && !star3Triggered && targetPercent >= 0.99f)
            {
                star3Triggered = true;
                if (stars.Length > 2 && stars[2] != null)
                {
                    stars[2].SetActive(true);
                }
            }

            yield return null;
        }

        // Đảm bảo hình ảnh fill hiển thị đúng giá trị cuối cùng khi hoạt ảnh kết thúc
        if (winFillImage != null)
        {
            winFillImage.fillAmount = targetPercent;
        }

        // Đảm bảo số phần trăm hiển thị chính xác giá trị cuối cùng
        if (winTextRatio != null)
        {
            float percent = targetPercent * 100f;
            winTextRatio.text = $"{Mathf.RoundToInt(percent)} %";
        }

        // Quét lại để đảm bảo không bị thiếu sao khi tỉ lệ đạt mốc nhưng bị trễ khung hình
        if (targetPercent >= 0.33f && !star1Triggered && stars.Length > 0 && stars[0] != null)
        {
            stars[0].SetActive(true);
        }

        if (targetPercent >= 0.66f && !star2Triggered && stars.Length > 1 && stars[1] != null)
        {
            stars[1].SetActive(true);
        }

        if (targetPercent >= 0.99f && !star3Triggered && stars.Length > 2 && stars[2] != null)
        {
            stars[2].SetActive(true);
        }
    }
}