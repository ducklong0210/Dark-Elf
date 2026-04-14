using UnityEngine;

[CreateAssetMenu(fileName = "newLookForPlayerData", menuName = "Data/State Data/Look For Player")]
public class D_LookForPlayerState : ScriptableObject
{
    // chưa  cần sử dụng
    public int amountOfTurns = 2; // số lần enemy quay mặt để tìm kiếm
    public float timeBetweenTurns = 0.75f; // thời gian giữa mỗi lần quay mặt
}
