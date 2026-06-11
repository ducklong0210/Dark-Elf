using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ShopWeaponUIController : MonoBehaviour
{
    
    public GameObject productItemPrefab;
    public Transform contentContainer;
    public List<Sprite> shopSprites = new List<Sprite>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShopShow();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShopShow()
    {
        //Dọn dẹp toàn bộ sản phẩm cũ đang hiển thị
        foreach (Transform child in contentContainer)
        {
            Destroy(child.gameObject);
        }
        ShopWeapon();
    }

    private void ShopWeapon()
    {
        if (WeaponShopManager.instance == null)
        {
            WeaponShopManager.instance = FindAnyObjectByType<WeaponShopManager>();
            if (WeaponShopManager.instance == null)
            {
                GameObject mangerGo = new GameObject("WeaponShopManager");
                WeaponShopManager.instance =mangerGo.AddComponent<WeaponShopManager>();
            }
        }
        
        List<WeaponShopProduct> weaponShopProducts = WeaponShopManager.instance.products;

        for (int i = 0; i < weaponShopProducts.Count; i++)
        {
            WeaponShopProduct product = weaponShopProducts[i];
            GameObject itemUI = Instantiate(productItemPrefab, contentContainer); 
            itemUI.transform.localScale = Vector3.one;
            
            // Gán dữ liệu
            UIText.instance.SetText(itemUI,"NameText", product.name);
            UIText.instance.SetText(itemUI,"DescText", product.description);
            bool showGem = product.price_diamonds > 0;
            bool showGold = product.price_golds > 0;

            // Xử lý hiển thị Gem (Kim cương)
            Transform gemIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GemIcon");
            if (gemIcon != null) gemIcon.gameObject.SetActive(showGem);

            Transform gemText = UIText.instance.FindChildRecursive(itemUI.transform, "PriceText");
            if (gemText != null)
            {
                gemText.gameObject.SetActive(showGem);
                if (showGem) UIText.instance.SetText(itemUI, "PriceText", product.price_diamonds.ToString("N0") + " Gem");
            }

            // Xử lý hiển thị Gold (Vàng)
            Transform goldIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GoldIcon");
            if (goldIcon != null) goldIcon.gameObject.SetActive(showGold);

            Transform goldText = UIText.instance.FindChildRecursive(itemUI.transform, "PriceText");
            if (goldText != null)
            {
                goldText.gameObject.SetActive(showGold);
                if (showGold) UIText.instance.SetText(itemUI, "PriceText", product.price_golds.ToString("N0") + " Vàng");
            }
            
            // Gán hiển thị độ hiếm (Rarity)
            string rarityImageName = "rarity_" + product.rarity;
            if (UIText.instance.FindComponentInChild<Image>(itemUI, "RarityImg") != null)
            {
                UIText.instance.SetImage(itemUI, "RarityImg", rarityImageName);
            }
            else if (UIText.instance.FindComponentInChild<Image>(itemUI, "Rarity") != null)
            {
                UIText.instance.SetImage(itemUI, "Rarity", rarityImageName);
            }

            UIText.instance.SetImage(itemUI, "Icon", product.image_name);
            UIText.instance.SetBadgeActive(itemUI, "BestSeller", product.is_best_seller);
            UIText.instance.SetBadgeActive(itemUI, "Featured", product.is_featured);
            
            Button buyBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "BuyButton");
            if (buyBtn != null)
            {
                buyBtn.onClick.RemoveAllListeners();
                buyBtn.onClick.AddListener(() =>
                {
                    WeaponShopManager.instance.BuyWeapon(product.id);
                });
            }


        }
    }
}
