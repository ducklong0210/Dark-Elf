using UnityEngine;

[CreateAssetMenu(fileName ="newAggressiveWeaponData", menuName ="Data/Weapon Data/Aggressive Weapon")]
public class SO_AggressiveWeaponData : SO_Data
{
    [Header("Attack Setup")]
    public WeaponAttackDetails attackDetails;
}
