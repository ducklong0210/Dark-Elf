using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inventory : MonoBehaviour
{
    public GameObject inventoryItems;
    public Transform contentInventoryItems;

    void Start()
    {
        ShowInventory();
    }

    private void OnEnable()
    {
        ShowInventory();
    }

    public void ShowInventory()
    {
        if (contentInventoryItems == null || inventoryItems == null) return;

        // Dọn dẹp các slot hiển thị cũ
        foreach (Transform child in contentInventoryItems)
        {
            Destroy(child.gameObject);
        }

        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // Khai báo các slot trang bị chính
        var slots = new List<(string slotName, string equippedId, string slotType)>
        {
            ("Vũ khí", data.equippedWeaponId, "Vũ khí"),
            ("Mũ", data.equippedHelmetId, "Mũ"),
            ("Áo Giáp", data.equippedArmorId, "Áo Giáp"),
            ("Quần", data.equippedPantsId, "Quần"),
            ("Giày", data.equippedShoesId, "Giày")
        };

        foreach (var slot in slots)
        {
            GameObject itemUI = Instantiate(inventoryItems, contentInventoryItems);
            itemUI.transform.localScale = Vector3.one;
            itemUI.SetActive(true);

            // Tìm thông tin vật phẩm đang được mặc trong slot này
            WeaponShopProduct product = null;
            if (!string.IsNullOrEmpty(slot.equippedId) && WeaponShopManager.instance != null)
            {
                product = WeaponShopManager.instance.products.Find(p => p.id == slot.equippedId);
            }

            if (product != null)
            {
                // Nếu có trang bị ở slot này: hiển thị thông tin trang bị
                UIText.instance.SetText(itemUI, "NameText", $"{slot.slotName}: {product.name}");
                UIText.instance.SetText(itemUI, "DescText", product.description);
                UIText.instance.SetImage(itemUI, "Icon", product.image_name);

                // Nút tháo trang bị
                UIText.instance.SetText(itemUI, "PriceText", "Tháo");
                
                Button actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "BuyButton");
                if (actionBtn == null) actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "EquipButton");
                if (actionBtn == null) actionBtn = itemUI.GetComponentInChildren<Button>();

                if (actionBtn != null)
                {
                    actionBtn.gameObject.SetActive(true);
                    TMP_Text btnText = actionBtn.GetComponentInChildren<TMP_Text>();
                    if (btnText != null) btnText.text = "Tháo";

                    actionBtn.onClick.RemoveAllListeners();
                    actionBtn.onClick.AddListener(() =>
                    {
                        InventoryManager.instance.UnequipItem(slot.slotType);
                        
                        // Cập nhật lại cả Túi đồ và Hành trang UI
                        ShowInventory();
                        
                        Bag bagUI = FindAnyObjectByType<Bag>();
                        if (bagUI != null)
                        {
                            bagUI.ShowBag();
                        }
                    });
                }

                // Độ hiếm
                string rarityImageName = "Rarity_" + product.rarity;
                Transform rarityParent = UIText.instance.FindChildRecursive(itemUI.transform, rarityImageName);
                if (rarityParent != null)
                {
                    rarityParent.gameObject.SetActive(true);
                }

                UIText.instance.SetBadgeActive(itemUI, "Featured", true);
            }
            else
            {
                // Nếu slot này trống: hiển thị trạng thái trống
                UIText.instance.SetText(itemUI, "NameText", $"{slot.slotName}: Trống");
                UIText.instance.SetText(itemUI, "DescText", "Chưa trang bị vật phẩm.");
                
                // Đặt ảnh icon mặc định trống hoặc ẩn icon
                Transform iconTrans = UIText.instance.FindChildRecursive(itemUI.transform, "Icon");
                if (iconTrans != null)
                {
                    Image img = iconTrans.GetComponent<Image>();
                    if (img != null) img.sprite = null;
                }

                // Ẩn nút "Tháo" vì slot đang trống
                Button actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "BuyButton");
                if (actionBtn == null) actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "EquipButton");
                if (actionBtn == null) actionBtn = itemUI.GetComponentInChildren<Button>();

                if (actionBtn != null)
                {
                    actionBtn.gameObject.SetActive(false);
                }

                // Ẩn độ hiếm và các huy hiệu
                UIText.instance.SetBadgeActive(itemUI, "Featured", false);
                UIText.instance.SetBadgeActive(itemUI, "BestSeller", false);
            }

            // Tắt biểu tượng vàng / kim cương
            Transform gemIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GemIcon");
            if (gemIcon != null) gemIcon.gameObject.SetActive(false);
            Transform goldIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GoldIcon");
            if (goldIcon != null) goldIcon.gameObject.SetActive(false);
        }
    }
}
