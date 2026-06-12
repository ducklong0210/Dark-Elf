using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Bag : MonoBehaviour
{
    public GameObject bagItemPrefab;
    public Transform contentBagItems;

    void Start()
    {
        ShowBag();
    }

    private void OnEnable()
    {
        ShowBag();
    }

    public void ShowBag()
    {
        if (contentBagItems == null || bagItemPrefab == null) return;

        // Dọn dẹp các vật phẩm cũ đang hiển thị
        foreach (Transform child in contentBagItems)
        {
            Destroy(child.gameObject);
        }

        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        if (data.ownedItemIds == null || data.ownedItemIds.Count == 0)
        {
            Debug.Log("Bag: Túi đồ trống.");
            return;
        }

        if (WeaponShopManager.instance == null || WeaponShopManager.instance.products == null) return;

        foreach (string itemId in data.ownedItemIds)
        {
            WeaponShopProduct product = WeaponShopManager.instance.products.Find(p => p.id == itemId);
            if (product == null) continue;

            // Xác định xem item này có đang được mặc trên người không
            bool isEquipped = (data.equippedWeaponId == itemId ||
                               data.equippedHelmetId == itemId ||
                               data.equippedArmorId == itemId ||
                               data.equippedPantsId == itemId ||
                               data.equippedShoesId == itemId);

            GameObject itemUI = Instantiate(bagItemPrefab, contentBagItems);
            itemUI.transform.localScale = Vector3.one;
            itemUI.SetActive(true);

            // Gán thông tin hiển thị
            UIText.instance.SetText(itemUI, "NameText", product.name);
            UIText.instance.SetText(itemUI, "DescText", product.description);
            UIText.instance.SetImage(itemUI, "Icon", product.image_name);

            // Tắt biểu tượng vàng / kim cương nếu có
            Transform gemIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GemIcon");
            if (gemIcon != null) gemIcon.gameObject.SetActive(false);
            Transform goldIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GoldIcon");
            if (goldIcon != null) goldIcon.gameObject.SetActive(false);

            // Nút hành động: Nếu đang mặc thì hiển thị "Tháo", chưa mặc hiển thị "Mặc"
            string actionText = isEquipped ? "Tháo" : "Mặc";
            UIText.instance.SetText(itemUI, "PriceText", actionText);

            Button actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "BuyButton");
            if (actionBtn == null) actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "EquipButton");
            if (actionBtn == null) actionBtn = itemUI.GetComponentInChildren<Button>();

            if (actionBtn != null)
            {
                TMP_Text btnText = actionBtn.GetComponentInChildren<TMP_Text>();
                if (btnText != null) btnText.text = actionText;

                actionBtn.onClick.RemoveAllListeners();
                actionBtn.onClick.AddListener(() =>
                {
                    if (isEquipped)
                    {
                        InventoryManager.instance.UnequipItem(product.type);
                    }
                    else
                    {
                        InventoryManager.instance.EquipItem(itemId);
                    }
                    
                    // Cập nhật cả Túi đồ và Hành trang nếu cả hai Panel đang hiển thị
                    ShowBag();
                    
                    Inventory inventoryUI = FindAnyObjectByType<Inventory>();
                    if (inventoryUI != null)
                    {
                        inventoryUI.ShowInventory();
                    }
                });
            }

            // Gán hiển thị độ hiếm (Rarity)
            string rarityImageName = "Rarity_" + product.rarity;
            Transform rarityParent = UIText.instance.FindChildRecursive(itemUI.transform, rarityImageName);
            if (rarityParent != null)
            {
                rarityParent.gameObject.SetActive(true);
            }

            // Kích hoạt Badge nếu đang trang bị
            UIText.instance.SetBadgeActive(itemUI, "Featured", isEquipped);
            UIText.instance.SetBadgeActive(itemUI, "BestSeller", false);
        }
    }
}
