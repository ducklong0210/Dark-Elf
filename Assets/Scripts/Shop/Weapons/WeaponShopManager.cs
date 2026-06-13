using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class WeaponShopManager : MonoBehaviour
{
    private static WeaponShopManager _instance;
    public static WeaponShopManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<WeaponShopManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("WeaponShopManager");
                    _instance = go.AddComponent<WeaponShopManager>();
                }
            }
            return _instance;
        }
        private set
        {
            _instance = value;
        }
    }

    [Header("Products Configuration")]
    public List<WeaponShopProduct> products = new List<WeaponShopProduct>();
    public string configFilePath;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            configFilePath = Path.Combine(Application.dataPath, "Data/shop_products.json");
            LoadProducts();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void LoadProducts()
    {
        if (File.Exists(configFilePath))
        {
            try
            {
                string jsonText = File.ReadAllText(configFilePath);
                WeaponShopListWrapper wrapper = JsonUtility.FromJson<WeaponShopListWrapper>(jsonText);
                if (wrapper != null && wrapper.products != null)
                {
                    products = wrapper.products;
                    Debug.Log("WeaponShopManager: Nạp danh sách vũ khí thành công! Tổng số gói: " + products.Count);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("WeaponShopManager: Lỗi khi đọc file JSON: " + e.Message);
            }
        }
        else
        {
            Debug.LogError("WeaponShopManager: Không thấy file cấu hình tại: " + configFilePath);
        }
    }

    public void BuyWeapon(string productId)
    {
        WeaponShopProduct product = products.Find(p => p.id == productId);
        if (product == null)
        {
            Debug.LogError("WeaponShopManager: Không tìm thấy gói vũ khí có ID = " + productId);
            return;
        }

        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null)
        {
            Debug.LogError("WeaponShopManager: Không tìm thấy SaveManager hoặc dữ liệu người chơi!");
            return;
        }

        // Kiểm tra xem người chơi đã sở hữu món đồ này chưa
        if (SaveManager.instance.currentPlayerData.ownedItemIds == null)
        {
            SaveManager.instance.currentPlayerData.ownedItemIds = new List<string>();
        }
        if (SaveManager.instance.currentPlayerData.ownedItemIds.Contains(product.id))
        {
            Debug.LogWarning("WeaponShopManager: Bạn đã sở hữu vật phẩm này rồi!");
            return;
        }

        int currentDiamonds = SaveManager.instance.currentPlayerData.diamons;
        int currentGold = SaveManager.instance.currentPlayerData.coins;

        // Kiểm tra xem người chơi có đủ tiền không (phải đủ cả hai loại giá nếu có)
        if (currentDiamonds < product.price_diamonds)
        {
            Debug.LogWarning("WeaponShopManager: Không đủ Kim Cương để mua sản phẩm!");
            return;
        }
        if (currentGold < product.price_golds)
        {
            Debug.LogWarning("WeaponShopManager: Không đủ Vàng để mua sản phẩm!");
            return;
        }

        // Thực hiện giao dịch: Trừ kim cương và Trừ vàng trực tiếp trong Save Data
        int newDiamonds = currentDiamonds - product.price_diamonds;
        int newGold = currentGold - product.price_golds;

        SaveManager.instance.currentPlayerData.diamons = newDiamonds;
        SaveManager.instance.currentPlayerData.coins = newGold;

        // Thêm vật phẩm vào túi đồ (ownedItemIds)
        SaveManager.instance.currentPlayerData.ownedItemIds.Add(product.id);

        // Lưu dữ liệu vào file lưu trữ ngay lập tức
        SaveManager.instance.SavePlayerData();
        
        // Đồng bộ lên các Manager trong màn chơi Gameplay (nếu có trong Scene hiện tại)
        if (DiamonManager.instance != null)
        {
            DiamonManager.instance.SetDiamon(newDiamonds);
        }
        if (CoinManager.instance != null)
        {
            CoinManager.instance.SetCoin(newGold);
        }

        Debug.Log("WeaponShopManager: Mua vũ khí '" + product.name + "' thành công! Trừ " + product.price_diamonds + " Kim Cương và " + product.price_golds + " Vàng. Phần thưởng (rewards): " + product.rewards);
    }
}
