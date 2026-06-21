using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inventory : MonoBehaviour
{
    public static Inventory instance;
    public GameObject inventoryItems;
    public Transform contentInventoryItems;

    public TextMeshProUGUI textUpdateHP;
    public TextMeshProUGUI textUpdateMP;
    public TextMeshProUGUI textUpdateDame;

    [Header("Fixed Equipment Images (Drag & Drop)")]
    public Image weaponImage;

    public Image helmetImage;
    public Image bodyImage;
    public Image pantsImage;
    public Image shoesImage;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        ShowInventory();
    }

    private void OnEnable()
    {
        ShowInventory();
    }

    private string lastWeaponId;
    private string lastHelmetId;
    private string lastArmorId;
    private string lastPantsId;
    private string lastShoesId;
    private bool initialDrawDone = false;

    void Update()
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // Lấy chỉ số HP và MP thực tế/liên tục từ PlayerHealth.instance (nếu đang trong scene chơi)
        int currentHP = (PlayerHealth.instance != null) ? PlayerHealth.instance.currentHealthHP : data.currentHP;
        int currentMP = (PlayerHealth.instance != null) ? PlayerHealth.instance.currentHealthMP : data.currentMP;

        if (textUpdateHP != null)
        {
            textUpdateHP.text = currentHP + " / " + data.hpMax;
        }

        if (textUpdateMP != null)
        {
            textUpdateMP.text = currentMP + " / " + data.mpMax;
        }

        if (textUpdateDame != null)
        {
            textUpdateDame.text = data.damage.ToString();
        }

        bool hasProducts = WeaponShopManager.instance != null && WeaponShopManager.instance.products != null &&
                           WeaponShopManager.instance.products.Count > 0;

        // Tự động vẽ lại hành trang nếu có thay đổi trang bị mặc trên người hoặc chưa vẽ thành công lần đầu khi có dữ liệu
        if (data.equippedWeaponId != lastWeaponId ||
            data.equippedHelmetId != lastHelmetId ||
            data.equippedArmorId != lastArmorId ||
            data.equippedPantsId != lastPantsId ||
            data.equippedShoesId != lastShoesId ||
            (!initialDrawDone && hasProducts))
        {
            lastWeaponId = data.equippedWeaponId;
            lastHelmetId = data.equippedHelmetId;
            lastArmorId = data.equippedArmorId;
            lastPantsId = data.equippedPantsId;
            lastShoesId = data.equippedShoesId;

            if (hasProducts)
            {
                initialDrawDone = true;
            }

            ShowInventory();
        }
    }

    public void ShowInventory()
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // Cập nhật trực tiếp 5 ô ảnh trang bị cố định từ Inspector
        UpdateSlotImage(weaponImage, data.equippedWeaponId, "Vũ khí");
        UpdateSlotImage(helmetImage, data.equippedHelmetId, "Mũ");
        UpdateSlotImage(bodyImage, data.equippedArmorId, "Áo Giáp");
        UpdateSlotImage(pantsImage, data.equippedPantsId, "Quần");

        // --- Cập nhật danh sách cuộn cũ làm Fallback ---
        bool hasFixedImages = (weaponImage != null || helmetImage != null || bodyImage != null || pantsImage != null ||
                               shoesImage != null);

        if (hasFixedImages)
        {
            // Nếu dùng chế độ ô ảnh cố định, dọn sạch content list cũ để tránh hiển thị song song
            if (contentInventoryItems != null)
            {
                foreach (Transform child in contentInventoryItems)
                {
                    Destroy(child.gameObject);
                }
            }
        }
        else if (contentInventoryItems != null && inventoryItems != null)
        {
            // Dọn dẹp các slot hiển thị cũ
            foreach (Transform child in contentInventoryItems)
            {
                Destroy(child.gameObject);
            }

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

                WeaponShopProduct product = null;
                if (!string.IsNullOrEmpty(slot.equippedId) && WeaponShopManager.instance != null)
                {
                    product = WeaponShopManager.instance.products.Find(p => p.id == slot.equippedId);
                }

                if (product != null)
                {
                    UIText.instance.SetText(itemUI, "NameText", $"{slot.slotName}: {product.name}");
                    UIText.instance.SetText(itemUI, "DescText", product.description);
                    UIText.instance.SetImage(itemUI, "Icon", product.image_name);

                    UIText.instance.SetText(itemUI, "PriceText", "Tháo");

                    Button actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "BuyButton");
                    if (actionBtn == null)
                        actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "EquipButton");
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
                            ShowInventory();
                            Bag bagUI = FindAnyObjectByType<Bag>();
                            if (bagUI != null) bagUI.ShowBag();
                        });
                    }

                    string rarityImageName = "Rarity_" + product.rarity;
                    Transform rarityParent = UIText.instance.FindChildRecursive(itemUI.transform, rarityImageName);
                    if (rarityParent != null) rarityParent.gameObject.SetActive(true);

                    UIText.instance.SetBadgeActive(itemUI, "Featured", true);
                }
                else
                {
                    UIText.instance.SetText(itemUI, "NameText", $"{slot.slotName}: Trống");
                    UIText.instance.SetText(itemUI, "DescText", "Chưa trang bị vật phẩm.");

                    Transform iconTrans = UIText.instance.FindChildRecursive(itemUI.transform, "Icon");
                    if (iconTrans != null)
                    {
                        Image img = iconTrans.GetComponent<Image>();
                        if (img != null) img.sprite = null;
                    }

                    Button actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "BuyButton");
                    if (actionBtn == null)
                        actionBtn = UIText.instance.FindComponentInChild<Button>(itemUI, "EquipButton");
                    if (actionBtn == null) actionBtn = itemUI.GetComponentInChildren<Button>();

                    if (actionBtn != null) actionBtn.gameObject.SetActive(false);

                    UIText.instance.SetBadgeActive(itemUI, "Featured", false);
                    UIText.instance.SetBadgeActive(itemUI, "BestSeller", false);
                }

                Transform gemIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GemIcon");
                if (gemIcon != null) gemIcon.gameObject.SetActive(false);
                Transform goldIcon = UIText.instance.FindChildRecursive(itemUI.transform, "GoldIcon");
                if (goldIcon != null) goldIcon.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Cập nhật UI Image trực tiếp cho một Slot cố định được kéo thả
    /// </summary>
    private void UpdateSlotImage(Image slotImage, string equippedId, string slotType)
    {
        if (slotImage == null) return;

        WeaponShopProduct product = null;
        if (!string.IsNullOrEmpty(equippedId) && WeaponShopManager.instance != null &&
            WeaponShopManager.instance.products != null)
        {
            product = WeaponShopManager.instance.products.Find(p => p.id == equippedId);
        }

        if (product != null)
        {
            // Tải ảnh từ thư mục Resources/UI/Products/
            Sprite loadedSprite = Resources.Load<Sprite>("UI/Products/" + product.image_name);
            if (loadedSprite != null)
            {
                slotImage.sprite = loadedSprite;
                slotImage.gameObject.SetActive(true);

                Color c = slotImage.color;
                c.a = 1f; // Hiện rõ ảnh trang bị
                slotImage.color = c;
            }
            else
            {
                Debug.LogWarning($"Inventory: Không tìm thấy ảnh '{product.image_name}' trong Resources/UI/Products/");
            }

            // Gán sự kiện Click vào chính Image (hoặc Button đính kèm trên nó) để tháo trang bị
            Button btn = slotImage.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() =>
                {
                    InventoryManager.instance.UnequipItem(slotType);
                    ShowInventory();
                    Bag bagUI = FindAnyObjectByType<Bag>();
                    if (bagUI != null) bagUI.ShowBag();
                });
            }
        }
        else
        {
            // Trống: Làm trong suốt ảnh (hoặc gán sprite mặc định của bạn nếu có)
            slotImage.sprite = null;
            Color c = slotImage.color;
            c.a = 0f; // Trong suốt để lộ khung ô trống bên dưới
            slotImage.color = c;

            Button btn = slotImage.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
            }
        }
    }
}