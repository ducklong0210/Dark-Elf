using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Bag : MonoBehaviour
{
    public GameObject bagItemPrefab;
    public Transform contentBagItems;

    [Header("Detail Popup Configuration")]
    public GameObject detailPopupPanel; // Panel chi tiết hiển thị khi click vật phẩm

    private string lastBagWeaponId;
    private string lastBagHelmetId;
    private string lastBagArmorId;
    private string lastBagPantsId;
    private string lastBagShoesId;
    private bool initialBagDrawDone = false;


    void Start()
    {
        ShowBag();
    }

    void Update()
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        bool hasProducts = WeaponShopManager.instance != null && WeaponShopManager.instance.products != null &&
                           WeaponShopManager.instance.products.Count > 0;

        if (data.equippedWeaponId != lastBagWeaponId ||
            data.equippedHelmetId != lastBagHelmetId ||
            data.equippedArmorId != lastBagArmorId ||
            data.equippedPantsId != lastBagPantsId ||
            data.equippedShoesId != lastBagShoesId ||
            (!initialBagDrawDone && hasProducts))
        {
            lastBagWeaponId = data.equippedWeaponId;
            lastBagHelmetId = data.equippedHelmetId;
            lastBagArmorId = data.equippedArmorId;
            lastBagPantsId = data.equippedPantsId;
            lastBagShoesId = data.equippedShoesId;

            if (hasProducts)
            {
                initialBagDrawDone = true;
            }

            ShowBag();
        }
    }

    private void OnEnable()
    {
        ShowBag();
    }

    public void ShowBag()
    {
        if (contentBagItems == null || bagItemPrefab == null) return;

        // Ẩn panel chi tiết khi vẽ lại túi đồ
        if (detailPopupPanel != null)
        {
            detailPopupPanel.SetActive(false);
        }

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

            // Nếu đang trang bị (mặc) thì không hiển thị trong túi đồ (Bag)
            if (isEquipped) continue;

            GameObject itemUI = Instantiate(bagItemPrefab, contentBagItems);
            itemUI.transform.localScale = Vector3.one;
            itemUI.SetActive(true);
            // Gán thông tin hiển thị
            UIText.instance.SetImage(itemUI, "Icon", product.image_name);

            // Bắt sự kiện click để hiển thị chi tiết vật phẩm
            Button clickTarget = itemUI.GetComponent<Button>();
            if (clickTarget == null)
            {
                // Nếu root không có Button, thử tìm hoặc thêm Button vào Icon (ảnh vật phẩm)
                Transform iconTrans = UIText.instance.FindChildRecursive(itemUI.transform, "Icon");
                if (iconTrans != null)
                {
                    clickTarget = iconTrans.gameObject.GetComponent<Button>();
                    if (clickTarget == null)
                    {
                        clickTarget = iconTrans.gameObject.AddComponent<Button>();
                    }
                }
            }

            if (clickTarget != null)
            {
                clickTarget.onClick.RemoveAllListeners();
                clickTarget.onClick.AddListener(() => { ShowDetailPopup(product); });
            }

            // Nút hành động: Nếu đang mặc thì hiển thị "Tháo", chưa mặc hiển thị "Mặc"
            string actionText = isEquipped ? "Tháo" : "Mặc";
            UIText.instance.SetText(itemUI, "UseText", actionText);

            Button actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "ButtonUse");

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
        }
    }

    /// <summary>
    /// Hiển thị panel chi tiết thông tin của trang bị khi người chơi click chọn
    /// </summary>
    public void ShowDetailPopup(WeaponShopProduct product)
    {
        if (detailPopupPanel == null)
        {
            Debug.LogWarning("Bag: Chưa gán detailPopupPanel trong Inspector.");
            return;
        }

        // Bật panel chi tiết
        detailPopupPanel.SetActive(true);

        // Gán thông tin hiển thị cho panel chi tiết
        UIText.instance.SetText(detailPopupPanel, "NameText", product.name);
        UIText.instance.SetText(detailPopupPanel, "DescText", product.description);
        UIText.instance.SetImage(detailPopupPanel, "Icon", product.image_name);

        // Tự động bật/tắt khung độ hiếm (Rarity_0, Rarity_1, Rarity_2, Rarity_3) trên panel chi tiết
        for (int i = 0; i <= 3; i++)
        {
            Transform rarityParent = UIText.instance.FindChildRecursive(detailPopupPanel.transform, "Rarity_" + i);
            if (rarityParent != null)
            {
                rarityParent.gameObject.SetActive(i == product.rarity);
            }
        }

        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // Xác định xem item này có đang được mặc trên người không
        bool isEquipped = (data.equippedWeaponId == product.id ||
                           data.equippedHelmetId == product.id ||
                           data.equippedArmorId == product.id ||
                           data.equippedPantsId == product.id ||
                           data.equippedShoesId == product.id);

        // 1. Nút Mặc / Tháo (Equip/Unequip Button) trong bảng chi tiết
        Button equipBtn = UIText.instance.FindComponentInChild<Button>(detailPopupPanel, "EquipButton");
        if (equipBtn != null)
        {
            equipBtn.gameObject.SetActive(true);
            string actionText = isEquipped ? "Tháo" : "Mặc";

            // Đặt text hiển thị trên Button Mặc / Tháo
            TMP_Text btnText = equipBtn.GetComponentInChildren<TMP_Text>();
            if (btnText != null) btnText.text = actionText;
            else
            {
                Text legacyText = equipBtn.GetComponentInChildren<Text>();
                if (legacyText != null) legacyText.text = actionText;
            }

            equipBtn.onClick.RemoveAllListeners();
            equipBtn.onClick.AddListener(() =>
            {
                if (isEquipped)
                {
                    InventoryManager.instance.UnequipItem(product.type);
                }
                else
                {
                    InventoryManager.instance.EquipItem(product.id);
                }

                // Cập nhật lại Túi đồ và Hành trang UI
                ShowBag();
                Inventory inventoryUI = FindAnyObjectByType<Inventory>();
                if (inventoryUI != null) inventoryUI.ShowInventory();

                // Cập nhật lại chính bảng chi tiết này để thay đổi trạng thái Mặc/Tháo
                ShowDetailPopup(product);
            });
        }

        // 2. Nút Bỏ ra (Discard Button) trong bảng chi tiết
        Button discardBtn = UIText.instance.FindComponentInChild<Button>(detailPopupPanel, "DiscardButton");
        if (discardBtn != null)
        {
            discardBtn.gameObject.SetActive(true);
            TMP_Text btnText = discardBtn.GetComponentInChildren<TMP_Text>();
            if (btnText != null) btnText.text = "Bỏ ra";
            else
            {
                Text legacyText = discardBtn.GetComponentInChildren<Text>();
                if (legacyText != null) legacyText.text = "Bỏ ra";
            }

            discardBtn.onClick.RemoveAllListeners();
            discardBtn.onClick.AddListener(() =>
            {
                // Nếu đang mặc thì tháo ra trước
                if (isEquipped)
                {
                    InventoryManager.instance.UnequipItem(product.type);
                }

                // Xóa vật phẩm khỏi danh sách sở hữu (mất luôn)
                if (data.ownedItemIds.Contains(product.id))
                {
                    data.ownedItemIds.Remove(product.id);
                }

                // Lưu dữ liệu lại
                SaveManager.instance.SavePlayerData();

                // Đóng bảng chi tiết
                detailPopupPanel.SetActive(false);

                // Cập nhật lại Túi đồ và Hành trang UI
                ShowBag();
                Inventory inventoryUI = FindAnyObjectByType<Inventory>();
                if (inventoryUI != null) inventoryUI.ShowInventory();
            });
        }

        // Tìm nút Đóng (Close Button) trong panel và gán sự kiện tắt panel
        Button closeBtn = UIText.instance.FindComponentInChild<Button>(detailPopupPanel, "CloseButton");

        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveAllListeners();
            closeBtn.onClick.AddListener(() => { detailPopupPanel.SetActive(false); });
        }
    }
}