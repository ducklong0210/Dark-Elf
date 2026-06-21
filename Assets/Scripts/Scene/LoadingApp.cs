using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingApp : MonoBehaviour
{
    public static string sceneName = "MenuNew";

    [Header("UI References")] public GameObject loadingScreen;
    public TextMeshProUGUI loadingText;

    private float loadingTime = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Bắt đầu quá trình tải tài nguyên và chuyển Scene
        StartCoroutine(LoadSceneWithResourcesRoutine(sceneName));
    }

    private IEnumerator LoadSceneWithResourcesRoutine(string targetScene)
    {
        float timeElapsed = 0f;
        bool resourcesLoaded = false;

        // tải tài nguyên chạy ngầm
        StartCoroutine(PreloadResourcesRoutine(() => { resourcesLoaded = true; }));

        // Chạy Loading 
        while (timeElapsed < loadingTime || !resourcesLoaded)
        {
            timeElapsed += Time.deltaTime;
            // Tính toán % tiến trình
            float progress = Mathf.Clamp01(timeElapsed / loadingTime);
            // Nếu tài nguyên chưa tải xong nhưng thời gian tối thiểu đã hết, giữ thanh ở 99% để chờ
            if (!resourcesLoaded && progress >= 0.99f)
            {
                progress = 0.99f;
            }

            // Cập nhật giao diện UI
            if (loadingScreen != null)
            {
                Image fillImage = loadingScreen.GetComponent<Image>();
                if (fillImage != null)
                {
                    fillImage.fillAmount = progress;
                }
            }

            if (loadingText != null)
            {
                loadingText.text = (progress * 100).ToString("F0") + "%";
            }

            yield return null;
        }

        // Đảm bảo thanh loading đạt 100% trước khi chuyển scene
        if (loadingScreen != null)
        {
            Image fillImage = loadingScreen.GetComponent<Image>();
            if (fillImage != null)
            {
                fillImage.fillAmount = 1f;
            }
        }

        if (loadingText != null)
        {
            loadingText.text = "100%";
        }

        yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene(targetScene);
    }

    // Nạp dữ liệu game và tài nguyên (ảnh, dữ liệu save, cấu hình JSON) vào bộ nhớ đệm RAM ngầm
    private IEnumerator PreloadResourcesRoutine(Action onComplete)
    {
        Debug.Log("LoadingApp: Bắt đầu nạp trước tài nguyên game...");

        // 1. Kiểm tra / Tải dữ liệu Save của người chơi (vàng, kim cương...)
        if (SaveManager.instance != null)
        {
            Debug.Log("- Đang nạp dữ liệu Save Coin/Diamond...");
            // Giao dịch đọc file save đã tự chạy ở Awake của SaveManager, 
            // nhưng bạn có thể gọi thêm các hàm nạp dữ liệu cụ thể tại đây nếu cần.
        }

        yield return new WaitForSeconds(0.1f); // Tạm dừng 1 frame tránh nghẽn

        // 2. Kích hoạt sớm dữ liệu Shop (tự động đọc các file JSON nạp lên RAM)
        if (DiamondShopManager.instance == null)
        {
            GameObject diaGo = new GameObject("DiamondShopManager (Preloaded)");
            DiamondShopManager.instance = diaGo.AddComponent<DiamondShopManager>();
        }

        if (GoldShopManager.instance == null)
        {
            GameObject goldGo = new GameObject("GoldShopManager (Preloaded)");
            GoldShopManager.instance = goldGo.AddComponent<GoldShopManager>();
        }

        if (WeaponShopManager.instance == null)
        {
            GameObject weaponGo = new GameObject("WeaponShopManager (Preloaded)");
            WeaponShopManager.instance = weaponGo.AddComponent<WeaponShopManager>();
        }

        yield return new WaitForSeconds(0.1f);

        // Điều này giúp mở shop lần đầu không bị khựng hình (stutter) do tải ảnh đồng bộ.
        string[] productImages = new string[]
        {
            "diamond_pack_small",
            "diamond_pack_medium",
            "diamond_pack_large",
            "gold_pack_small",
            "gold_pack_medium",
            "gold_pack_large"
        };

        foreach (string imgName in productImages)
        {
            // Tải bất đồng bộ (Async) ảnh vào RAM
            ResourceRequest request = Resources.LoadAsync<Sprite>("UI/Products/" + imgName);
            while (!request.isDone)
            {
                yield return null;
            }

            Debug.Log($"- Preloaded Sprite: UI/Products/{imgName}");
        }

        Debug.Log("LoadingApp: Hoàn tất nạp trước toàn bộ tài nguyên game!");
        onComplete?.Invoke();
    }
}