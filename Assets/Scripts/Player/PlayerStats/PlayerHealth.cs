using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float maxHealthHP;
    [SerializeField] float maxHealthMP;
    public float currentHealthHP; // máu hiện tại
    public float currentHealthMP;

    public PlayerStats playerStats;
    private static PlayerHealth instance;
    [SerializeField]private GameObject damepopup; // Prefab hiển thị damage (cần gán trong Inspector)
   
    public static PlayerHealth gI()
    {
        return instance;
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    
    // update  hp
    private void Start()
    {
        currentHealthHP = maxHealthHP;
        playerStats.UpdateBarHP(currentHealthHP, maxHealthHP);
        currentHealthMP = maxHealthMP;
        playerStats.UpdateBarHP(currentHealthMP, maxHealthMP);
    }

    public void TakeDamage(float damage)
    {
        currentHealthHP -= damage;
        if (currentHealthHP <= 0) currentHealthHP = 0;

        if (damepopup != null)
        {
            Vector3 spawnPosition = transform.position + new Vector3(UnityEngine.Random.Range(-0.3f, 0.3f), 1.5f, 0);
            GameObject damageTextInstance = Instantiate(damepopup, spawnPosition, Quaternion.identity);
            
            // Lấy TextMeshPro component từ instance và gán số damage
            damageTextInstance.GetComponentInChildren<TextMeshProUGUI>().text = damage.ToString();
            
        }
        playerStats.UpdateBarHP(currentHealthHP, maxHealthHP);
    }


    private void Update()
    {
       
    }
}