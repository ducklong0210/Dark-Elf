using UnityEngine;

[CreateAssetMenu(fileName = "newMoveStateData", menuName = "Data/State Data/Move State")]
public class D_MoveState : ScriptableObject
{
    public float movementSpeed = 3f; // tốc độ cơ bản
    public float moveDistance = 5f; // khoảng cách dđi từ vị trí ban đầu
}
