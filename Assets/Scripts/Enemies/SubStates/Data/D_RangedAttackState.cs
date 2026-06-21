using UnityEngine;

[CreateAssetMenu(fileName = "_RangedAttackStateData", menuName = "Data/State Data/Ranged Attack State")]
public class D_RangedAttackState : ScriptableObject
{
    // tấn công tầm xa
    public GameObject projectile;
    public float projectileDamage = 10f; // sát thương
    public float projectileSpeed = 12f; // Tốc độ
    public float projectileTravelDistance; // khoảng cách
    public float attackCoolDown = 1.5f; // delay quái đánh 1 lần
    
}