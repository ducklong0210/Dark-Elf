using UnityEngine;

[CreateAssetMenu(fileName = "_MeleeAttackStateData", menuName = "Data/State Data/Melee Attack State Data")]
public class
    D_MeleeAttackState : ScriptableObject
{
    public float attackRadius = 0.5f;
    public int attackDame = 10;
        
    public Vector2 knocknackAngle = Vector2.one; // đẩy lùi về sau
    public float knockbackStrength = 10f; // đẩy về bao nhiêu
    public float attackCoolDown = 1.5f; // delay quái đánh 1 lần

    public LayerMask whatIsPlayer;
}