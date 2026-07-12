using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class DiamondShopManager : MonoBehaviour
{
    public static DiamondShopManager instance;

    [Header("Products Configuration")] public List<DiamondShopProduct> products = new List<DiamondShopProduct>();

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
        configFilePath = Path.Combine(Application.dataPath, "Data/diamond_shop_products.json");
        LoadProducts();
    }

    private void LoadProducts()
    {
        try
        {
            // Tải file JSON từ Resources
            TextAsset jsonAsset = Resources.Load<TextAsset>("Data/diamond_shop_products");
            if (jsonAsset != null)
            {
                // giải mã json sang dạng mà unity đọc được
                DiamondShopListWrapper wrapper = JsonUtility.FromJson<DiamondShopListWrapper>(jsonAsset.text);
                if (wrapper != null && wrapper.products != null)
                {
                    products = wrapper.products;
                    Debug.Log("DiamondShopManager: Nạp danh sách gói Kim Cương thành công! Tổng số gói: " +
                              products.Count);
                }
            }
            else
            {
                Debug.LogError(
                    "DiamondShopManager: Không tìm thấy file cấu hình trong Resources tại: Data/diamond_shop_products");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("DiamondShopManager: Lỗi khi đọc file JSON từ Resources: " + e.Message);
        }
    }

    public void BuyDiamondPack(string productId)
    {
        DiamondShopProduct product = products.Find(p => p.id == productId);
        if (product == null)
        {
            Debug.LogError("DiamondShopManager: Không tìm thấy gói Kim Cương có ID = " + productId);
            return;
        }

        Debug.Log("DiamondShopManager: Đang xử lý giao dịch mua gói '" + product.name + "'...");

        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            // Cộng trực tiếp vào Save Data
            SaveManager.instance.currentPlayerData.diamons += product.diamond_reward;
            int newDiamonds = SaveManager.instance.currentPlayerData.diamons;

            // Ghi đè vào file Save lưu trữ ngay lập tức
            SaveManager.instance.SavePlayerData();

            // Nếu đang ở màn chơi Gameplay, đồng bộ giá trị và cập nhật UI gameplay
            if (DiamonManager.instance != null)
            {
                DiamonManager.instance.SetDiamon(newDiamonds);
            }

            suceessBuy.SetActive(true);
            Debug.Log("DiamondShopManager: Nạp thành công! Đã cộng " + product.diamond_reward +
                      " Kim Cương. Tổng số Kim Cương hiện tại: " + newDiamonds);
        }
        else
        {
            failBuy.SetActive(true);
            Debug.LogError("DiamondShopManager: Không tìm thấy SaveManager hoặc dữ liệu người chơi chưa được nạp!");
        }
    }
}