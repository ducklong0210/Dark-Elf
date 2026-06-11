using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopGemUIController : MonoBehaviour
{
    [Header("UI Templates")]
    public GameObject productItemPrefab;
    public Transform contentContainer;
    public List<Sprite> shopSprites = new List<Sprite>();
    
    [Header("Shop State")]
    public bool showDiamondShopOnStart = true; // shop gem hay shop gold

    private void Start()
    {
        // Hiển thị shop mặc định khi bắt đầu
        ShowShop(showDiamondShopOnStart);
    }

    /// <summary>
    /// Hiển thị Shop tương ứng (True: Diamond Shop, False: Gold Shop)
    /// </summary>
    public void ShowShop(bool isDiamondShop)
    {
        //Dọn dẹp toàn bộ sản phẩm cũ đang hiển thị
        foreach (Transform child in contentContainer)
        {
            Destroy(child.gameObject);
        }

        // Tạo UI tương ứng cho từng loại Shop
        if (isDiamondShop)
        {
            DisplayDiamondShop();
        }
        else
        {
            DisplayGoldShop();
        }
    }

    /// <summary>
    /// Hiển thị danh sách sản phẩm nạp Kim Cương (Tiền thật VND -> Kim Cương)
    /// </summary>
    private void DisplayDiamondShop()
    {
        if (DiamondShopManager.instance == null)
        {
            DiamondShopManager.instance = FindObjectOfType<DiamondShopManager>();
            if (DiamondShopManager.instance == null)
            {
                GameObject managerGo = new GameObject("DiamondShopManager");
                DiamondShopManager.instance = managerGo.AddComponent<DiamondShopManager>();
            }
        }

        List<DiamondShopProduct> diamondProducts = DiamondShopManager.instance.products;

        for (int i = 0; i < diamondProducts.Count; i++)
        {
            DiamondShopProduct product = diamondProducts[i];
            GameObject itemUI = Instantiate(productItemPrefab, contentContainer);
            itemUI.transform.localScale = Vector3.one;

            // Gán dữ liệu Chữ
            UIText.instance.SetText(itemUI, "NameText", product.name);
            UIText.instance.SetText(itemUI, "DescText", product.description);
            UIText.instance.SetText(itemUI, "PriceText", product.price_vnd.ToString("N0") + "đ");

            // Gán Ảnh
            UIText.instance.SetImage(itemUI, "Icon", product.image_name);
            
            // Gán hiển thị Nổi bật / Bán chạy
            UIText.instance.SetBadgeActive(itemUI, "BestSeller", product.is_best_seller);
            UIText.instance.SetBadgeActive(itemUI, "Featured", product.is_featured);
            // Gán sự kiện click nút mua
            Button buyBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "BuyButton");
            if (buyBtn != null)
            {
                buyBtn.onClick.RemoveAllListeners();
                buyBtn.onClick.AddListener(() =>
                {
                    DiamondShopManager.instance.BuyDiamondPack(product.id);
                });
            }
        }
    }

    /// <summary>
    /// Hiển thị danh sách gói đổi Vàng (Kim Cương -> Vàng)
    /// </summary>
    private void DisplayGoldShop()
    {
        if (GoldShopManager.instance == null)
        {
            GoldShopManager.instance = FindObjectOfType<GoldShopManager>();
            if (GoldShopManager.instance == null)
            {
                GameObject managerGo = new GameObject("GoldShopManager");
                GoldShopManager.instance = managerGo.AddComponent<GoldShopManager>();
            }
        }

        List<GoldShopProduct> goldProducts = GoldShopManager.instance.products;

        for (int i = 0; i < goldProducts.Count; i++)
        {
            GoldShopProduct product = goldProducts[i];
            GameObject itemUI = Instantiate(productItemPrefab, contentContainer);
            itemUI.transform.localScale = Vector3.one;

            // Gán dữ liệu Chữ
            UIText.instance.SetText(itemUI, "NameText", product.name);
            UIText.instance.SetText(itemUI, "DescText", product.description);
            UIText.instance.SetText(itemUI, "PriceText", product.price_diamonds.ToString("N0") + " Gem");

            // Gán Ảnh
            UIText.instance.SetImage(itemUI, "Icon", product.image_name);

            // Gán hiển thị Nổi bật / Bán chạy 
            UIText.instance.SetBadgeActive(itemUI, "BestSeller", product.is_best_seller);
            UIText.instance.SetBadgeActive(itemUI, "Featured", product.is_featured);

            // Gán sự kiện click nút mua
            Button buyBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "BuyButton");
            if (buyBtn != null)
            {
                buyBtn.onClick.RemoveAllListeners();
                buyBtn.onClick.AddListener(() =>
                {
                    GoldShopManager.instance.BuyGoldPack(product.id);
                });
            }
        }
    }

    
}
