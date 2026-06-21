using System.Collections.Generic;
using UnityEngine;

public class PlayerData
{
    public int currentHP = 120; // máu hiện tại
    public int currentMP = 120;
    public int hpMax = 120;
    public int mpMax = 120;
    public int coins = 20;

    // vị trí player
    public float x;
    public float y;
    public float z;

    public int level;
    public int diamons = 10; // kim cương 
    public int damage = 20; // Sát thương cộng thêm từ trang bị shop

    // Chỉ số gốc (Base stats)
    public int hpMaxBase = 120;
    public int mpMaxBase = 120;
    public int damageBase = 20;

    // Hệ thống túi đồ và trang bị mặc trên người
    public List<string> ownedItemIds = new List<string>();
    public string equippedWeaponId = "";
    public string equippedHelmetId = "";
    public string equippedArmorId = "";
    public string equippedPantsId = "";
    public string equippedShoesId = "";
}