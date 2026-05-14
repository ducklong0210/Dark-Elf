using Unity.Cinemachine;
using UnityEngine;

public class PlayerSpawns : MonoBehaviour
{
    public GameObject playerPrefab;
    public Transform playerSpawnPoint;
    
    void Start()
    {
        SpawnPlayer();
        CoinManager.instance.SetCoin(SaveManager.instance.currentPlayerData.coins);
    }
    public void SpawnPlayer()
    {
        Vector3 spawnPosition = playerSpawnPoint.position;

        if (SaveManager.instance != null && SaveManager.instance.currentPlayerData != null)
        {
            float x = SaveManager.instance.currentPlayerData.x;
            float y = SaveManager.instance.currentPlayerData.y;
            float z = SaveManager.instance.currentPlayerData.z;
            if (x != 0 && y != 0)
            {
                spawnPosition = new Vector3(x, y, z);
            }
        }
        GameObject player = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
        CinemachineCamera camScript = FindAnyObjectByType<CinemachineCamera>();
        if (camScript != null)
        {
            camScript.Follow = player.transform;
        }
    }
}