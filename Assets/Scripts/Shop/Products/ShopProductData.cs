using System;
using System.Collections.Generic;

// các class này để chứa data từ json
[System.Serializable]
public class WeaponStats
{
    public int damage;
    public int hp;
    public int mp;
}

[System.Serializable]
public class WeaponShopProduct
{
    public string id;
    public string name;
    public string type;
    public int rarity;
    public WeaponStats stats;
    public string description;
    public string image_name;
    public int price_diamonds;
    public int price_golds;
    public int rewards;
    public bool is_best_seller; // Bán nhiều nhất
    public bool is_featured; // Nổi bật
}

[System.Serializable]
public class WeaponShopListWrapper
{
    public List<WeaponShopProduct> products;
}

[System.Serializable]
public class DiamondShopProduct
{
    public string id;
    public string name;
    public string description;
    public string image_name;
    public int price_vnd;
    public int diamond_reward;
    public bool is_best_seller; // Bán nhiều nhất
    public bool is_featured; // Nổi bật
}

[System.Serializable]
public class DiamondShopListWrapper
{
    public List<DiamondShopProduct> products;
}

[System.Serializable]
public class GoldShopProduct
{
    public string id;
    public string name;
    public string description;
    public string image_name;
    public int price_diamonds;
    public int gold_reward;
    public bool is_best_seller; // Bán nhiều nhất
    public bool is_featured; // Nổi bật
}

[System.Serializable]
public class GoldShopListWrapper
{
    public List<GoldShopProduct> products;
}