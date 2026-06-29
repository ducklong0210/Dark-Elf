// InventoryManager: Quản lý trang bị, gỡ trang bị và tính toán lại thuộc tính cộng thêm vào PlayerStats

using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        RecalculatePlayerStats();
    }

    //Mặc đồ vào
    // Trang bị vật phẩm vào cơ thể và tính toán lại chỉ số cộng thêm
    public void EquipItem(string itemId)
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // 1. Kiểm tra quyền sở hữu: Người chơi phải mua vật phẩm này trước (tồn tại trong ownedItemIds) mới được mặc
        if (data.ownedItemIds == null || !data.ownedItemIds.Contains(itemId))
        {
            Debug.LogWarning(
                $"InventoryManager: Không thể trang bị vì bạn không sở hữu vật phẩm ID '{itemId}' trong túi đồ.");
            return;
        }

        // 2. Tìm thông tin chi tiết của vật phẩm từ cấu hình WeaponShopManager
        WeaponShopProduct product = null;
        if (WeaponShopManager.instance != null)
        {
            product = WeaponShopManager.instance.products.Find(p => p.id == itemId);
        }

        if (product == null)
        {
            Debug.LogError($"InventoryManager: Không tìm thấy thông tin sản phẩm cho ID '{itemId}'.");
            return;
        }

        // 3. Phân loại và gán ID vật phẩm vào đúng slot trang bị trên nhân vật
        switch (product.type)
        {
            case "Vũ khí":
                data.equippedWeaponId = itemId; // Trang bị Vũ khí
                break;
            case "Mũ":
                data.equippedHelmetId = itemId; // Trang bị Mũ bảo hiểm
                break;
            case "Áo Giáp":
                data.equippedArmorId = itemId; // Trang bị Áo giáp bảo vệ
                break;
            case "Quần":
                data.equippedPantsId = itemId; // Trang bị Quần
                break;
            default:
                Debug.LogWarning($"InventoryManager: Loại trang bị '{product.type}' không hợp lệ.");
                return;
        }

        Debug.Log($"InventoryManager: Đã trang bị '{product.name}' vào slot {product.type}.");

        // 4. Kích hoạt tính toán lại chỉ số HP, MP, Sát thương sau khi mặc đồ mới
        RecalculatePlayerStats();
    }

    // tháo đồ ra
    // Tháo trang bị khỏi slot trên người và tính toán lại chỉ số
    public void UnequipItem(string slotType)
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // 1. Reset ID trang bị về rỗng tương ứng với slot tháo ra
        switch (slotType)
        {
            case "Vũ khí":
                data.equippedWeaponId = ""; // Tháo vũ khí
                break;
            case "Mũ":
                data.equippedHelmetId = ""; // Tháo mũ
                break;
            case "Áo Giáp":
                data.equippedArmorId = ""; // Tháo giáp
                break;
            case "Quần":
                data.equippedPantsId = ""; // Tháo quần
                break;
            default:
                Debug.LogWarning($"InventoryManager: Loại đồ '{slotType}' không hợp lệ.");
                return;
        }

        Debug.Log($"InventoryManager: Đã tháo đồ khỏi slot {slotType}.");

        // 2. Cập nhật lại chỉ số nhân vật (trừ đi chỉ số của món đồ vừa tháo)
        RecalculatePlayerStats();
    }

    // tính toán lại chỉ số max của player khi mặc thêm đồ mới
    // Tính toán lại lượng chỉ số HP, MP, Sát thương cộng thêm dựa trên các trang bị đang mặc trên người
    public void RecalculatePlayerStats()
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // 1. Khởi động các chỉ số cộng dồn từ mốc chỉ số cơ bản (base stats) của Player
        int totalHpMax = data.hpMaxBase;
        int totalMpMax = data.mpMaxBase;
        int totalDamage = data.damageBase;

        // 2. Định nghĩa một hàm cục bộ (lambda action) để tra cứu sản phẩm trong shop và cộng dồn chỉ số của nó
        System.Action<string> addStatFromItem = (itemId) =>
        {
            if (string.IsNullOrEmpty(itemId)) return;
            WeaponShopProduct product = null;
            if (WeaponShopManager.instance != null)
            {
                product = WeaponShopManager.instance.products.Find(p => p.id == itemId);
            }

            if (product != null && product.stats != null)
            {
                totalHpMax += product.stats.hp; // Cộng máu
                totalMpMax += product.stats.mp; // Cộng mana
                totalDamage += product.stats.damage; // Cộng sát thương
            }
        };

        // 3. Thực hiện cộng dồn chỉ số cho cả 4 slot trang bị đang mặc
        addStatFromItem(data.equippedWeaponId);
        addStatFromItem(data.equippedHelmetId);
        addStatFromItem(data.equippedArmorId);
        addStatFromItem(data.equippedPantsId);

        // Lưu giữ các chỉ số tối đa cũ để tính chênh lệch tăng thêm
        int oldHpMax = data.hpMax;
        int oldMpMax = data.mpMax;

        // 4. Cập nhật các chỉ số tối đa mới vào PlayerData
        data.hpMax = totalHpMax;
        data.mpMax = totalMpMax;
        data.damage = totalDamage;

        // 5. Nếu máu/mana tối đa tăng lên, ta cộng thêm lượng tăng chênh lệch này trực tiếp vào lượng HP/MP hiện tại của dữ liệu lưu
        if (data.hpMax > oldHpMax)
        {
            data.currentHP += (data.hpMax - oldHpMax);
        }

        if (data.mpMax > oldMpMax)
        {
            data.currentMP += (data.mpMax - oldMpMax);
        }

        // Đảm bảo HP và MP không vượt quá tối đa hoặc nhỏ hơn 0
        if (data.currentHP > data.hpMax) data.currentHP = data.hpMax;
        if (data.currentHP < 0) data.currentHP = 0;
        if (data.currentMP > data.mpMax) data.currentMP = data.mpMax;
        if (data.currentMP < 0) data.currentMP = 0;

        // 6. Đồng bộ các chỉ số mới này lên đối tượng PlayerHealth đang chạy trong màn chơi (Gameplay)
        if (PlayerHealth.instance != null)
        {
            if (data.hpMax > oldHpMax)
            {
                PlayerHealth.instance.currentHealthHP += (data.hpMax - oldHpMax);
            }

            if (data.mpMax > oldMpMax)
            {
                PlayerHealth.instance.currentHealthMP += (data.mpMax - oldMpMax);
            }

            // Giới hạn giá trị của PlayerHealth thực tế tránh vượt ngưỡng
            if (PlayerHealth.instance.currentHealthHP > data.hpMax)
                PlayerHealth.instance.currentHealthHP = data.hpMax;
            if (PlayerHealth.instance.currentHealthHP < 0)
                PlayerHealth.instance.currentHealthHP = 0;

            if (PlayerHealth.instance.currentHealthMP > data.mpMax)
                PlayerHealth.instance.currentHealthMP = data.mpMax;
            if (PlayerHealth.instance.currentHealthMP < 0)
                PlayerHealth.instance.currentHealthMP = 0;

            // Yêu cầu thanh máu UI trên màn hình vẽ lại ngay lập tức
            PlayerHealth.instance.UpdateUIHealth();
        }

        // 7. Ghi đè chỉ số mới này xuống file Save trên đĩa để tránh mất dữ liệu
        SaveManager.instance.SavePlayerData();
        Debug.Log(
            $"InventoryManager: Tính toán lại chỉ số thành công. HP Max: {data.hpMax}, MP Max: {data.mpMax}, Sát thương: {data.damage}");
    }
}