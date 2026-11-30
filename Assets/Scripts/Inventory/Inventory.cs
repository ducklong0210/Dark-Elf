// Inventory: Giao diện hiển thị danh sách trang bị đã sở hữu và các slot đồ đang mặc trên người

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inventory : MonoBehaviour
{
    public static Inventory instance;
    public GameObject inventoryItems; // khung chứa các item
    public Transform contentInventoryItems; // khu vực hiển thị item

    public TextMeshProUGUI textUpdateHP; // text hiển thị hp hiện tại / hp tối đa
    public TextMeshProUGUI textUpdateMP; // text hiển thị mp hiện tại / mp tối đa
    public TextMeshProUGUI textUpdateDame; // text hiển thị sát thương tối đa

    public Image weaponImage; // ảnh vũ khí
    public Image helmetImage; // ảnh mũ
    public Image bodyImage; // ảnh áo giáp
    public Image pantsImage; // ảnh quần

    private string lastWeaponId; // id vũ khí cuối cùng
    private string lastHelmetId; // id mũ cuối cùng
    private string lastArmorId; // id áo giáp cuối cùng
    private string lastPantsId; // id quần cuối cùng
    private bool initialDrawDone = false; // đã vẽ UI lần đầu tiên chưa
    private int lastDisplayedCurrentHP = int.MinValue;
    private int lastDisplayedMaxHP = int.MinValue;
    private int lastDisplayedCurrentMP = int.MinValue;
    private int lastDisplayedMaxMP = int.MinValue;
    private int lastDisplayedDamage = int.MinValue;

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


    void Update()
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // 1. Đồng bộ HP/MP liên tục từ thực thể đang chạy (PlayerHealth) nếu đang chơi trong màn. 
        // Nếu không có màn chơi (ở Main Menu hoặc Loading), lấy giá trị tĩnh đã lưu trong Save File (data.currentHP)
        int currentHP = (PlayerHealth.instance != null) ? PlayerHealth.instance.currentHealthHP : data.currentHP;
        int currentMP = (PlayerHealth.instance != null) ? PlayerHealth.instance.currentHealthMP : data.currentMP;

        // 2. Gán chuỗi hiển thị lên TextMeshPro cho các chỉ số
        if (textUpdateHP != null)
        {
            if (currentHP != lastDisplayedCurrentHP || data.hpMax != lastDisplayedMaxHP)
            {
                textUpdateHP.text = currentHP + " / " + data.hpMax;
                lastDisplayedCurrentHP = currentHP;
                lastDisplayedMaxHP = data.hpMax;
            }
        }

        if (textUpdateMP != null)
        {
            if (currentMP != lastDisplayedCurrentMP || data.mpMax != lastDisplayedMaxMP)
            {
                textUpdateMP.text = currentMP + " / " + data.mpMax;
                lastDisplayedCurrentMP = currentMP;
                lastDisplayedMaxMP = data.mpMax;
            }
        }

        if (textUpdateDame != null)
        {
            if (data.damage != lastDisplayedDamage)
            {
                textUpdateDame.text = data.damage.ToString();
                lastDisplayedDamage = data.damage;
            }
        }

        bool hasProducts = WeaponShopManager.instance != null && WeaponShopManager.instance.products != null &&
                           WeaponShopManager.instance.products.Count > 0;

        // 3. Kiểm tra nếu có bất kỳ sự thay đổi trang bị nào trên cơ thể nhân vật thì vẽ lại danh sách item trong hành trang
        if (data.equippedWeaponId != lastWeaponId ||
            data.equippedHelmetId != lastHelmetId ||
            data.equippedArmorId != lastArmorId ||
            data.equippedPantsId != lastPantsId ||
            (!initialDrawDone && hasProducts))
        {
            lastWeaponId = data.equippedWeaponId;
            lastHelmetId = data.equippedHelmetId;
            lastArmorId = data.equippedArmorId;
            lastPantsId = data.equippedPantsId;

            // lần đầu tiên vẽ danh sách item trong hòm đồ
            if (hasProducts)
            {
                initialDrawDone = true;
            }

            // Gọi hàm vẽ lại danh sách item trong hòm đồ
            ShowInventory();
        }
    }

    // Vẽ lại danh sách vật phẩm trong hòm đồ lên giao diện UI
    public void ShowInventory()
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // Cập nhật trực tiếp 4 ô ảnh trang bị cố định từ Inspector
        UpdateSlotImage(weaponImage, data.equippedWeaponId, "Vũ khí");
        UpdateSlotImage(helmetImage, data.equippedHelmetId, "Mũ");
        UpdateSlotImage(bodyImage, data.equippedArmorId, "Áo Giáp");
        UpdateSlotImage(pantsImage, data.equippedPantsId, "Quần");

        // Cập nhật danh sách cuộn cũ
        bool hasFixedImages = (weaponImage != null || helmetImage != null || bodyImage != null || pantsImage != null);

        if (hasFixedImages)
        {
            // dọn sạch content list cũ để tránh hiển thị song song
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
                ("Quần", data.equippedPantsId, "Quần")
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
                    Debug.LogError(" Lỗi không tồn tại sản phẩm");
                }
            }
        }
    }

    // Cập nhật UI Image cho một Slot cố định
    private void UpdateSlotImage(Image slotImage, string equippedId, string slotType)
    {
        if (slotImage == null) return;

        WeaponShopProduct product = null;
        if (!string.IsNullOrEmpty(equippedId) && WeaponShopManager.instance != null &&
            WeaponShopManager.instance.products != null)
        {
            product = WeaponShopManager.instance.products.Find(p => p.id == equippedId);
        }

        // 1. Nếu có trang bị trong slot này
        if (product != null)
        {
            // Tải tài nguyên Sprite động từ thư mục Resources bằng Tên ảnh đã định dạng
            Sprite loadedSprite = Resources.Load<Sprite>("UI/Products/" + product.image_name);
            if (loadedSprite != null)
            {
                slotImage.sprite = loadedSprite; // Đắp ảnh lên ô giao diện
                slotImage.gameObject.SetActive(true);

                // Thiết lập độ đục (Alpha) bằng 1.0f để làm hiện rõ trang bị lên
                Color c = slotImage.color;
                c.a = 1f; // Hiện rõ ảnh trang bị
                slotImage.color = c;

                Button btn = slotImage.GetComponent<Button>();

                // Tự động thêm Button nếu chưa có để bắt sự kiện click
                if (btn == null)
                {
                    btn = slotImage.gameObject.AddComponent<Button>();
                }

                if (btn != null)
                {
                    btn.onClick.RemoveAllListeners(); // xóa hết sự kiện cũ
                    btn.onClick.AddListener(() =>
                    {
                        Bag bagUI = FindAnyObjectByType<Bag>();
                        if (bagUI != null)
                        {
                            bagUI.ShowDetailPopup(product); // mở ra bảng chi tiết
                        }
                        else
                        {
                            Debug.LogWarning("Inventory: Không tìm thấy đối tượng Bag để hiển thị detail popup.");
                        }
                    });
                }
            }
            else
            {
                Debug.LogWarning($"Inventory: Không tìm thấy ảnh '{product.image_name}' trong Resources/UI/Products/");
            }
        }
        else
        {
            // Trống: Làm trong suốt ảnh 
            slotImage.sprite = null; // xóa ảnh hiện tại
            Color c = slotImage.color; // lấy màu gốc
            c.a = 0f; // Trong suốt để lộ khung ô trống bên dưới
            slotImage.color = c; // gán lại màu đã chỉnh

            // Xóa toàn bộ sự kiện bấm (click) của ô trống tránh lỗi
            Button btn = slotImage.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
            }
        }
    }
}