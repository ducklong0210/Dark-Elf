using UnityEngine;

[CreateAssetMenu(fileName = "newWeaponData", menuName = "Data/Weapon Data/Weapon")]
public class SO_Data : ScriptableObject
{
    // Tốc độ di chuyển
    public float movementSpeed { get; protected set; }
}