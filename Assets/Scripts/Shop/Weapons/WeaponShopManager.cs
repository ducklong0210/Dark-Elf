using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class WeaponShopManager : MonoBehaviour
{
    public static WeaponShopManager instance;

    [Header("Products Configuration")] public List<WeaponShopProduct> products = new List<WeaponShopProduct>();
    public string configFilePath;
    public GameObject suceessBuy;
    public GameObject failBuy;
    public GameObject hasProductBuy;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Cập nhật lại các tham chiếu UI của Scene mới cho instance 
            instance.suceessBuy = this.suceessBuy;
            instance.failBuy = this.failBuy;
            instance.hasProductBuy = this.hasProductBuy;
            return;
        }

        if (suceessBuy != null) suceessBuy.SetActive(false);
        if (failBuy != null) failBuy.SetActive(false);
        if (hasProductBuy != null) hasProductBuy.SetActive(false);
        configFilePath = Path.Combine(Application.dataPath, "Data/shop_products.json"); // đường dẫn file json
        LoadProducts();
    }

    private void LoadProducts()
    {
        try
        {
            // Tải file JSON từ Resources
            TextAsset jsonAsset = Resources.Load<TextAsset>("Data/shop_products");
            if (jsonAsset != null)
            {
                // giải mã json sang dạng mà unity đọc được
                WeaponShopListWrapper wrapper = JsonUtility.FromJson<WeaponShopListWrapper>(jsonAsset.text);
                if (wrapper != null && wrapper.products != null)
                {
                    products = wrapper.products;
                    Debug.Log("WeaponShopManager: Nạp danh sách vũ khí thành công! Tổng số gói: " + products.Count);
                }
            }
            else
            {
                Debug.LogError("WeaponShopManager: Không thấy file cấu hình trong Resources tại: Data/shop_products");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("WeaponShopManager: Lỗi khi đọc file JSON từ Resources: " + e.Message);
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
            hasProductBuy.SetActive(true);
            Debug.LogWarning("WeaponShopManager: Bạn đã sở hữu vật phẩm này rồi!");
            return;
        }

        int currentDiamonds = SaveManager.instance.currentPlayerData.diamons;
        int currentGold = SaveManager.instance.currentPlayerData.coins;

        // Kiểm tra xem người chơi có đủ tiền không (phải đủ cả hai loại giá nếu có)
        if (currentDiamonds < product.price_diamonds)
        {
            failBuy.SetActive(true);
            Debug.LogWarning("WeaponShopManager: Không đủ Kim Cương để mua sản phẩm!");
            return;
        }

        if (currentGold < product.price_golds)
        {
            failBuy.SetActive(true);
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

        suceessBuy.SetActive(true);
        Debug.Log("WeaponShopManager: Mua vũ khí '" + product.name + "' thành công! Trừ " + product.price_diamonds +
                  " Kim Cương và " + product.price_golds + " Vàng. Phần thưởng (rewards): " + product.rewards);
    }
}