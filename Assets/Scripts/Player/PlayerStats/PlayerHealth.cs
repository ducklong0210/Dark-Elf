using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    public int currentHealthHP; // tạo biến để gán data vào
    public int currentHealthMP;

    public PlayerStats playerStats;
    [SerializeField] private GameObject damepopup; // Prefab hiển thị damage (cần gán trong Inspector)

    public static PlayerHealth instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // update  hp
    private void Start()
    {
        if (playerStats == null)
        {
            playerStats = FindObjectOfType<PlayerStats>();
        }

        currentHealthHP = SaveManager.instance.currentPlayerData.currentHP;
        currentHealthMP = SaveManager.instance.currentPlayerData.currentMP;

        UpdateUIHealth();
    }

    public void TakeDamage(int damage)
    {
        currentHealthHP -= damage;
        if (currentHealthHP <= 0) currentHealthHP = 0;

        if (damepopup != null)
        {
            Vector3 spawnPosition = transform.position + new Vector3(0, 1f, 0);
            GameObject popupClone = Instantiate(damepopup, spawnPosition, Quaternion.identity, this.transform);
            TMP_Text textOfClone = popupClone.GetComponentInChildren<TMP_Text>();
            if (textOfClone != null)
            {
                textOfClone.text = "-" + damage.ToString();
            }
        }

        UpdateUIHealth();
    }

    public void UpdateUIHealth()
    {
        if (playerStats == null) return;
        playerStats.UpdateBarHP(currentHealthHP, SaveManager.instance.currentPlayerData.hpMax);
        playerStats.UpdateBarMP(currentHealthMP, SaveManager.instance.currentPlayerData.mpMax);
    }

    private void Update()
    {
    }
}