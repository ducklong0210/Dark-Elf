using UnityEngine;

[CreateAssetMenu(fileName = "newWeaponData", menuName = "Data/Weapon Data/Weapon")]
public class SO_Data : ScriptableObject
{
    public float movementSpeed{ get; protected set; }
}
