using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GoldShopManager : MonoBehaviour
{
    public static GoldShopManager instance;

    [Header("Products Configuration")] public List<GoldShopProduct> products = new List<GoldShopProduct>();

    private string configFilePath;
    public GameObject suceessBuy;
    public GameObject failBuy;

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
            return;
        }

        if (failBuy != null) failBuy.SetActive(false);
        if (suceessBuy != null) suceessBuy.SetActive(false);
        configFilePath = Path.Combine(Application.dataPath, "Data/gold_shop_products.json");
        LoadProducts();
    }

    private void LoadProducts()
    {
        try
        {
            // Tải file JSON từ Resources
            TextAsset jsonAsset = Resources.Load<TextAsset>("Data/gold_shop_products");
            if (jsonAsset != null)
            {
                // giải mã json sang dạng mà unity đọc được
                GoldShopListWrapper wrapper = JsonUtility.FromJson<GoldShopListWrapper>(jsonAsset.text);
                if (wrapper != null && wrapper.products != null)
                {
                    products = wrapper.products;
                    Debug.Log("GoldShopManager: Nạp danh sách đổi Vàng thành công! Tổng số gói: " + products.Count);
                }
            }
            else
            {
                Debug.LogError(
                    "GoldShopManager: Không tìm thấy file cấu hình trong Resources tại: Data/gold_shop_products");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("GoldShopManager: Lỗi khi đọc file JSON từ Resources: " + e.Message);
        }
    }

    public void BuyGoldPack(string productId)
    {
        // tìm sản phẩm theo id
        GoldShopProduct product = products.Find(p => p.id == productId);
        if (product == null)
        {
            Debug.LogError("GoldShopManager: Không tìm thấy gói đổi Vàng có ID = " + productId);
            return;
        }

        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null)
        {
            Debug.LogError("GoldShopManager: Không tìm thấy SaveManager hoặc dữ liệu người chơi chưa được nạp!");
            return;
        }

        int currentDiamonds = SaveManager.instance.currentPlayerData.diamons;

        // Kiểm tra xem người chơi có đủ kim cương không
        if (currentDiamonds < product.price_diamonds)
        {
            failBuy.SetActive(true);
            Debug.LogWarning("GoldShopManager: Không đủ Kim Cương! Yêu cầu: " + product.price_diamonds +
                             ", Hiện tại: " + currentDiamonds);
            return;
        }

        // Trừ kim cương và Cộng vàng 
        int newDiamonds = currentDiamonds - product.price_diamonds;
        int newGold = SaveManager.instance.currentPlayerData.coins + product.gold_reward;

        SaveManager.instance.currentPlayerData.diamons = newDiamonds;
        SaveManager.instance.currentPlayerData.coins = newGold;

        // Lưu dữ liệu vào file lưu trữ
        SaveManager.instance.SavePlayerData();

        // Đồng bộ lên các Manager trong màn chơi
        if (DiamonManager.instance != null)
        {
            DiamonManager.instance.SetDiamon(newDiamonds);
        }

        if (CoinManager.instance != null)
        {
            CoinManager.instance.SetCoin(newGold);
        }

        suceessBuy.SetActive(true);
        Debug.Log("GoldShopManager: Đổi vàng thành công! Trừ " + product.price_diamonds + " Kim Cương, Cộng " +
                  product.gold_reward + " Vàng. Vàng hiện tại: " + newGold);
    }
}