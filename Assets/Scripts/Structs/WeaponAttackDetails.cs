using UnityEngine;

//chi tiết đòn đánh
[System.Serializable]
public struct WeaponAttackDetails
{
    public int damageAmount; // Sát thương
    public float knockbackStrength; // Lực đẩy lùi
    public Vector2 knockbackAngle; // Góc đẩy lùi
}