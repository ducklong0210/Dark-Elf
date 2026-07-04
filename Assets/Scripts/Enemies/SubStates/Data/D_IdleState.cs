using UnityEngine;

[CreateAssetMenu(fileName = "_IdleStateData", menuName = "Data/State Data/Idle State")]
public class D_IdleState : ScriptableObject
{
    public float minIdleTime = 1f; // thời gian tối thiểu để đứng yên
    public float maxIdleTime = 2f; // thời gian tối đa để đứng yên
}