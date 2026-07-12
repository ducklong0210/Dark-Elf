using UnityEngine;

[CreateAssetMenu(fileName = "Base_EnemyData", menuName = "Data/Enemy Data/Base Data")]
public class D_Enemy : ScriptableObject
{
    public float damageHopSpeed = 3f; // độ cao khi bị đánh
    public float wallCheckDistance = 0.2f; // khoảng cách kiểm tra tường
    public float ledgeCheckDistance = 0.4f; // khoảng cách kiểm tra gờ
    public float groundCheckRadius = 0.3f; // bán kính kiểm tra mặt đất

    public float minAgroDistance = 3f; // khoảng cách tối thiểu để nhận biết player
    public float maxAgroDistance = 4f; // khoảng cách tối đa để nhận biết player

    // public float reviveTime = 120f; // thời gian hồi sinh
    public float closeRangeActionDistance = 1f; // khoảng cách để thực hiện hành động tầm gần

    // public GameObject hitParticle;

    public LayerMask whatIsGround;
    public LayerMask whatIsPlayer;
}