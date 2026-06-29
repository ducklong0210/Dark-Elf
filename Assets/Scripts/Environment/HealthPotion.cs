// HealthPotion: Vật phẩm bình hồi phục HP khi người chơi nhặt được

using System;
using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    [SerializeField] private int healAmount = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            PlayerHealth.instance.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}