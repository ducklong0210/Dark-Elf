// PlayerData: Cấu trúc dữ liệu lưu trữ thông tin nhân vật (HP, MP, Vàng, Kim Cương, Toạ độ, Cấp độ, Trang bị)
// PlayerData: Cấu trúc dữ liệu lưu trữ thông tin nhân vật (HP, MP, Vàng, Kim Cương, Tọa độ, Cấp độ, Trang bị)

using System.Collections.Generic;
using UnityEngine;

public class PlayerData
{
    public int currentHP; // máu hiện tại
    public int currentMP;
    public int hpMax;
    public int mpMax;
    public int coins = 20;

    // vị trí player
    public float x;
    public float y;
    public float z;

    public int level;
    public int diamons = 10; // kim cương 
    public int damage; // Sát thương cộng thêm từ trang bị shop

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
    // public string equippedShoesId = "";
}