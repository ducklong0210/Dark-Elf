using System.Collections.Generic;
using UnityEngine;

    [System.Serializable]
    public class InventoryItem
    {
        public string id;
        public string name;
        public string image_name;
        public string description;
        public int amount;
    }

    [System.Serializable]
    public class WeaponInventory
    {
        public List<InventoryItem> weaponsInventory;
    }

