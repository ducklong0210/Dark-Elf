using System.Collections.Generic;
using UnityEngine;

public class BagManager : MonoBehaviour
{
    public static BagManager instance;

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
        }
    }

    // thêm item vô túi
    public void AddOwnedItem(string itemId)
    {
        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            if (SaveManager.instance.currentPlayerData.ownedItemIds == null)
            {
                SaveManager.instance.currentPlayerData.ownedItemIds = new List<string>();
            }

            if (!SaveManager.instance.currentPlayerData.ownedItemIds.Contains(itemId))
            {
                SaveManager.instance.currentPlayerData.ownedItemIds.Add(itemId);
                SaveManager.instance.SavePlayerData();
                Debug.Log($"BagManager: Đã thêm đồ '{itemId}' vào túi đồ.");
            }
        }
    }

    // xóa item đi
    public void RemoveOwnedItem(string itemId)
    {
        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            if (SaveManager.instance.currentPlayerData.ownedItemIds != null &&
                SaveManager.instance.currentPlayerData.ownedItemIds.Contains(itemId))
            {
                SaveManager.instance.currentPlayerData.ownedItemIds.Remove(itemId);
                SaveManager.instance.SavePlayerData();
                Debug.Log($"BagManager: Đã xóa vật phẩm '{itemId}' khỏi túi đồ.");
            }
        }
    }

    // kiểm tra xem có đồ chưa
    public bool HasItem(string itemId)
    {
        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            Debug.LogWarning("WeaponShopManager: Bạn đã sở hữu vật phẩm này rồi!");
            return SaveManager.instance.currentPlayerData.ownedItemIds != null &&
                   SaveManager.instance.currentPlayerData.ownedItemIds.Contains(itemId);
        }

        return false;
    }
}