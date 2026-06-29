// SpawnPoint: Điểm xuất hiện của người chơi hoặc quái vật trong màn chơi

using System;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public static SpawnPoint instance;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    [Tooltip("ID duy nhất cho điểm spawn này, ví dụ: Map2_Start")]
    public string spawnPointID;

    private void OnDrawGizmos()
    {
        // Vẽ icon hoặc hình tròn biểu thị điểm spawn trong Scene View để dễ căn chỉnh
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position, transform.position + transform.up * 1f);
    }
}