using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class
    ShopWeaponUIController : MonoBehaviour
{
    public GameObject productItemPrefab;

    public Transform contentContainer;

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
                GameObject managerGo = new GameObject("WeaponShopManager");
                WeaponShopManager.instance = managerGo.AddComponent<WeaponShopManager>();
            }
        }

        // lấy danh sách vũ khí
        List<WeaponShopProduct> weaponShopProducts = WeaponShopManager.instance.products;
        if (weaponShopProducts == null) return;

        for (int i = 0; i < weaponShopProducts.Count; i++)
        {
            // lấy từng sản phẩm
            WeaponShopProduct product = weaponShopProducts[i];
            // tạo UI từ prefab
            GameObject itemUI = Instantiate(productItemPrefab, contentContainer);
            itemUI.transform.localScale = Vector3.one; // reset scale về 1

            // Gán dữ liệu Chữ
            UIText.instance.SetText(itemUI, "NameText", product.name);
            UIText.instance.SetText(itemUI, "DescText", product.description);
            bool showGem = product.price_diamonds > 0;
            bool showGold = product.price_golds > 0;

            // Xử lý hiển thị các Icon tương ứng
            Transform gemIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GemIcon");
            if (gemIcon != null) gemIcon.gameObject.SetActive(showGem);

            Transform goldIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GoldIcon");
            if (goldIcon != null) goldIcon.gameObject.SetActive(showGold);

            // Xử lý hiển thị PriceText duy nhất không hiển thị đồng thời
            Transform priceTextTrans = UIText.instance.FindChildRecursive(itemUI.transform, "PriceText");
            if (priceTextTrans != null)
            {
                bool hasPrice = showGem || showGold;
                priceTextTrans.gameObject.SetActive(hasPrice);
                if (hasPrice)
                {
                    if (showGem)
                    {
                        UIText.instance.SetText(itemUI, "PriceText", product.price_diamonds.ToString("N0") + " Gem");
                    }
                    else if (showGold)
                    {
                        UIText.instance.SetText(itemUI, "PriceText", product.price_golds.ToString("N0") + " Vàng");
                    }
                }
            }

            // Gán hiển thị độ hiếm (Rarity)
            string rarityImageName = "Rarity_" + product.rarity;
            //
            Transform rarityParent = UIText.instance.FindChildRecursive(itemUI.transform, rarityImageName);
            if (rarityParent != null)
            {
                rarityParent.gameObject.SetActive(true);
            }

            UIText.instance.SetImage(itemUI, "Icon", product.image_name);
            UIText.instance.SetBadgeActive(itemUI, "BestSeller", product.is_best_seller);
            UIText.instance.SetBadgeActive(itemUI, "Featured", product.is_featured);

            Button buyBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "BuyButton");
            if (buyBtn != null)
            {
                buyBtn.onClick.RemoveAllListeners();
                buyBtn.onClick.AddListener(() => { WeaponShopManager.instance.BuyWeapon(product.id); });
            }
        }
    }
}