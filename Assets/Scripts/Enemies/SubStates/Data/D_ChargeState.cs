using UnityEngine;

[CreateAssetMenu(fileName = "_ChargeData", menuName = "Data/State Data/Charge State")]
public class D_ChargeState : ScriptableObject
{
    public float chargeSpeed = 6f; // tốc độ lao tới

    public float chargeTime = 2f; // thời gian
}