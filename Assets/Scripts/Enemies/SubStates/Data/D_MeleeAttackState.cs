using UnityEngine;

[CreateAssetMenu (fileName = "newAttackStateData" , menuName = "Data/State Data/MeleeAttack State Data")]
public class D_MeleeAttackState : ScriptableObject
{
    public float attackRadius = 0.5f;
    public int attackDame = 10;

    public Vector2 knocknackAngle = Vector2.one;  // đẩy lùi về sau
    public float knockbackStrength = 10f; // đẩy về bao nhiêu
    
    public LayerMask whatIsPlayer;
    
    
}
