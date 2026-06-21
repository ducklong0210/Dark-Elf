using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private static SaveManager _instance;

    public static SaveManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<SaveManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("SaveManager");
                    _instance = go.AddComponent<SaveManager>();
                }
            }

            return _instance;
        }
        private set { _instance = value; }
    }


    public PlayerData currentPlayerData;
    public string filePathData;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            filePathData = Application.persistentDataPath + "/PlayerSaveData.dat";
            LoadDataStart();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void LoadDataStart()
    {
        if (File.Exists(filePathData)) // tồn tại data thì nạp vào
        {
            string jsonData = File.ReadAllText(filePathData);
            currentPlayerData = JsonUtility.FromJson<PlayerData>(jsonData);
            if (currentPlayerData == null)
            {
                currentPlayerData = new PlayerData();
            }

            if (currentPlayerData.ownedItemIds == null)
            {
                currentPlayerData.ownedItemIds = new List<string>();
            }

            if (currentPlayerData.equippedWeaponId == null) currentPlayerData.equippedWeaponId = "";
            if (currentPlayerData.equippedHelmetId == null) currentPlayerData.equippedHelmetId = "";
            if (currentPlayerData.equippedArmorId == null) currentPlayerData.equippedArmorId = "";
            if (currentPlayerData.equippedPantsId == null) currentPlayerData.equippedPantsId = "";
            if (currentPlayerData.equippedShoesId == null) currentPlayerData.equippedShoesId = "";
        }
        else
        {
            // tạo 1 nv mới nếu k có data
            currentPlayerData = new PlayerData();
        }
    }

    // khởi taạo nhân vật mới
    public void CreateNewPlayer()
    {
        currentPlayerData = new PlayerData();
        currentPlayerData.hpMaxBase = 120;
        currentPlayerData.mpMaxBase = 120;
        currentPlayerData.damageBase = 20;

        currentPlayerData.hpMax = currentPlayerData.hpMaxBase;
        currentPlayerData.mpMax = currentPlayerData.mpMaxBase;
        currentPlayerData.damage = currentPlayerData.damageBase;

        currentPlayerData.currentHP = currentPlayerData.hpMax;
        currentPlayerData.currentMP = currentPlayerData.mpMax;
        currentPlayerData.coins = 0;
        currentPlayerData.diamons = 0;

        currentPlayerData.ownedItemIds = new List<string>();
        currentPlayerData.equippedWeaponId = "";
        currentPlayerData.equippedHelmetId = "";
        currentPlayerData.equippedArmorId = "";
        currentPlayerData.equippedPantsId = "";
        currentPlayerData.equippedShoesId = "";

        currentPlayerData.x = -40f;
        currentPlayerData.y = 1f;
        currentPlayerData.z = 0f;

        // Lưu dữ liệu nhân vật mới xuống ổ cứng ngay lập tức
        SavePlayerData();

        LevelManager.instance.LoadScene("MapMain");
    }

    public void SavePlayerData()
    {
        if (currentPlayerData != null && currentPlayerData.currentHP <= 0)
        {
            Debug.LogWarning("Không lưu khi nv die");
            return;
        }

        // chuyển data thành chuổi json
        string data = JsonUtility.ToJson(currentPlayerData);
        // Ghi chuỗi vào ổ cứng
        File.WriteAllText(filePathData, data);
        Debug.Log(" Viết data vào game " + data);
    }

    public void LoadPlayerDataInMemory()
    {
        LoadDataStart();
    }

    public void LoadPlayerData()
    {
        if (File.Exists(filePathData))
        {
            currentPlayerData = JsonUtility.FromJson<PlayerData>(File.ReadAllText(filePathData));
            LevelManager.instance.LoadSceneByIndex(currentPlayerData.level);
        }
    }
}