using Unity.Cinemachine;
using UnityEngine;

public class PlayerSpawns : MonoBehaviour
{
    public GameObject playerPrefab;
    public Transform playerSpawnPoint;

    void Start()
    {
        SpawnPlayer();

        if (CoinManager.instance != null && SaveManager.instance != null &&
            SaveManager.instance.currentPlayerData != null)
        {
            CoinManager.instance.SetCoin(SaveManager.instance.currentPlayerData.coins);
        }

        if (DiamonManager.instance != null && SaveManager.instance != null &&
            SaveManager.instance.currentPlayerData != null)
        {
            DiamonManager.instance.SetDiamon(SaveManager.instance.currentPlayerData.diamons);
        }

        // lưu data khi vừa vô map
        if (Player.instance != null && SaveManager.instance != null)
        {
            Player.instance.SaveDataPlayer();
        }
    }

    public void SpawnPlayer()
    {
        Vector3 spawnPosition = playerSpawnPoint != null ? playerSpawnPoint.position : Vector3.zero;
        bool spawnedAtPoint = false;

        // 1. Thử spawn theo SpawnPoint ID được truyền từ map trước (qua LevelManager)
        if (LevelManager.instance != null && !string.IsNullOrEmpty(LevelManager.instance.targetSpawnPointID))
        {
            string targetID = LevelManager.instance.targetSpawnPointID;
            SpawnPoint[] spawnPoints = FindObjectsOfType<SpawnPoint>(true);

            Debug.Log("PlayerSpawns: Đang tìm SpawnPoint có ID = '" + targetID + "'. Tổng số SpawnPoint trong scene: " +
                      spawnPoints.Length);
            foreach (SpawnPoint sp in spawnPoints)
            {
                if (sp != null)
                {
                    Debug.Log("- Tìm thấy SpawnPoint: GameObject='" + sp.gameObject.name + "', ID='" + sp.spawnPointID +
                              "'");
                    if (sp.spawnPointID == targetID)
                    {
                        spawnPosition = sp.transform.position;
                        spawnedAtPoint = true;
                        Debug.Log("--> Khớp thành công! Dịch chuyển Player tới: " + targetID + " tại vị trí: " +
                                  spawnPosition);
                        break;
                    }
                }
            }

            if (!spawnedAtPoint)
            {
                Debug.LogWarning("--> KHÔNG tìm thấy SpawnPoint nào trùng khớp với ID '" + targetID + "'!");
            }

            // Xóa ID mục tiêu sau khi đã sử dụng để tránh lỗi ở các lần spawn sau
            LevelManager.instance.targetSpawnPointID = null;
        }

        // 2. Nếu không đi qua cổng chuyển scene (ví dụ load từ file save hoặc test trực tiếp)
        if (!spawnedAtPoint)
        {
            if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
            {
                float x = SaveManager.instance.currentPlayerData.x;
                float y = SaveManager.instance.currentPlayerData.y;
                float z = SaveManager.instance.currentPlayerData.z;
                if (x != 0 || y != 0)
                {
                    spawnPosition = new Vector3(x, y, z);
                    spawnedAtPoint = true;
                    Debug.Log("Spawn Player thành công tại vị trí đã lưu: " + spawnPosition);
                }
            }
        }

        // 3. Dự phòng cuối cùng: dùng vị trí mặc định của PlayerSpawns
        if (!spawnedAtPoint && playerSpawnPoint != null)
        {
            spawnPosition = playerSpawnPoint.position;
            Debug.Log("Spawn Player tại vị trí mặc định: " + spawnPosition);
        }

        GameObject player = null;
        if (Player.instance != null)
        {
            // Dịch chuyển Rigidbody2D trực tiếp để tránh hệ thống vật lý giữ tọa độ cũ (109)
            if (Player.instance.rb != null)
            {
                Player.instance.rb.position = spawnPosition;
                Player.instance.rb.linearVelocity = Vector2.zero;
            }

            // Dịch chuyển Transform
            Player.instance.transform.position = spawnPosition;

            // Buộc Unity đồng bộ hóa tọa độ vật lý ngay lập tức
            Physics2D.SyncTransforms();

            player = Player.instance.gameObject;
            Debug.Log("Dịch chuyển Player hiện tại tới vị trí spawn: " + spawnPosition);
        }
        else
        {
            // Nếu chưa có Player trong game (ví dụ bấm Play test thẳng trong Scene này), tạo mới
            player = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
            Debug.Log("Tạo mới Player tại vị trí spawn: " + spawnPosition);
        }

        // Đảm bảo Player.instance được thiết lập trạng thái đầy đủ ngay lập tức trước khi thực hiện các hoạt động khác (như Save)
        if (Player.instance != null)
        {
            Player.instance.ResetPlayerState();
        }

        CinemachineCamera[] cams = FindObjectsOfType<CinemachineCamera>(true);
        foreach (CinemachineCamera cam in cams)
        {
            if (cam != null && player != null)
            {
                cam.Follow = player.transform;
                Debug.Log("Gán Camera Follow thành công cho: " + cam.gameObject.name);
            }
        }
    }
}