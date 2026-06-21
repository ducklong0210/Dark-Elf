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
    public void EquipItem(string itemId)
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // Kiểm tra xem người chơi có sở hữu vật phẩm này trong túi đồ không
        if (data.ownedItemIds == null || !data.ownedItemIds.Contains(itemId))
        {
            Debug.LogWarning(
                $"InventoryManager: Không thể trang bị vì bạn không sở hữu vật phẩm ID '{itemId}' trong túi đồ.");
            return;
        }

        // Tìm thông tin vật phẩm để biết thuộc Slot nào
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

        // Trang bị vào slot tương ứng
        switch (product.type)
        {
            case "Vũ khí":
                data.equippedWeaponId = itemId;
                break;
            case "Mũ":
                data.equippedHelmetId = itemId;
                break;
            case "Áo Giáp":
                data.equippedArmorId = itemId;
                break;
            case "Quần":
                data.equippedPantsId = itemId;
                break;
            default:
                Debug.LogWarning($"InventoryManager: Loại trang bị '{product.type}' không hợp lệ.");
                return;
        }

        Debug.Log($"InventoryManager: Đã trang bị '{product.name}' vào slot {product.type}.");

        // Tính toán lại chỉ số nhân vật
        RecalculatePlayerStats();
    }

    // tháo đồ ra
    public void UnequipItem(string slotType)
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        switch (slotType)
        {
            case "Vũ khí":
                data.equippedWeaponId = "";
                break;
            case "Mũ":
                data.equippedHelmetId = "";
                break;
            case "Áo Giáp":
                data.equippedArmorId = "";
                break;
            case "Quần":
                data.equippedPantsId = "";
                break;
            default:
                Debug.LogWarning($"InventoryManager: Loại đồ '{slotType}' không hợp lệ.");
                return;
        }

        Debug.Log($"InventoryManager: Đã tháo đồ khỏi slot {slotType}.");

        // Tính toán lại chỉ số nhân vật
        RecalculatePlayerStats();
    }

    // tính toán lại chỉ số max của player khi mặc thêm đồ mới
    public void RecalculatePlayerStats()
    {
        if (SaveManager.instance == null || SaveManager.instance.currentPlayerData == null) return;
        PlayerData data = SaveManager.instance.currentPlayerData;

        // Bắt đầu từ chỉ số gốc
        int totalHpMax = data.hpMaxBase;
        int totalMpMax = data.mpMaxBase;
        int totalDamage = data.damageBase;

        // Helper cộng chỉ số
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
                totalHpMax += product.stats.hp;
                totalMpMax += product.stats.mp;
                totalDamage += product.stats.damage;
            }
        };

        addStatFromItem(data.equippedWeaponId);
        addStatFromItem(data.equippedHelmetId);
        addStatFromItem(data.equippedArmorId);
        addStatFromItem(data.equippedPantsId);
        addStatFromItem(data.equippedShoesId);

        int oldHpMax = data.hpMax;
        int oldMpMax = data.mpMax;

        // Gán chỉ số tối đa mới
        data.hpMax = totalHpMax;
        data.mpMax = totalMpMax;
        data.damage = totalDamage;

        // Nếu max HP/MP tăng lên, cộng thêm phần chênh lệch vào HP/MP hiện tại
        if (data.hpMax > oldHpMax)
        {
            data.currentHP += (data.hpMax - oldHpMax);
        }

        if (data.mpMax > oldMpMax)
        {
            data.currentMP += (data.mpMax - oldMpMax);
        }

        // Đảm bảo HP và MP không vượt quá tối đa
        if (data.currentHP > data.hpMax) data.currentHP = data.hpMax;
        if (data.currentHP < 0) data.currentHP = 0;
        if (data.currentMP > data.mpMax) data.currentMP = data.mpMax;
        if (data.currentMP < 0) data.currentMP = 0;

        // Đồng bộ sang PlayerHealth hiện tại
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

            if (PlayerHealth.instance.currentHealthHP > data.hpMax)
                PlayerHealth.instance.currentHealthHP = data.hpMax;
            if (PlayerHealth.instance.currentHealthHP < 0)
                PlayerHealth.instance.currentHealthHP = 0;

            if (PlayerHealth.instance.currentHealthMP > data.mpMax)
                PlayerHealth.instance.currentHealthMP = data.mpMax;
            if (PlayerHealth.instance.currentHealthMP < 0)
                PlayerHealth.instance.currentHealthMP = 0;

            PlayerHealth.instance.UpdateUIHealth();
        }

        // Lưu dữ liệu lại
        SaveManager.instance.SavePlayerData();
        Debug.Log(
            $"InventoryManager: Tính toán lại chỉ số thành công. HP Max: {data.hpMax}, MP Max: {data.mpMax}, Sát thương: {data.damage}");
    }
}