// WeaponAttackDetails: Cấu trúc chứa thông số chi tiết đòn đánh (sát thương, góc đẩy lùi, lực đẩy lùi)

using UnityEngine;

[System.Serializable]
public struct WeaponAttackDetails
{
    public int damageAmount; // Sát thương
    public float knockbackStrength; // Lực đẩy lùi
    public Vector2 knockbackAngle; // Góc đẩy lùi
}