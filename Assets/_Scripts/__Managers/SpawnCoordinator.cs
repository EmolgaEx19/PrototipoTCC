
using UnityEngine;

public class SpawnCoordinator : MonoBehaviour
{
    [Header("Espaçamento entre obstáculos")]
    [SerializeField, Min(0f)]
    private float minDangerousSpawnInterval = 1.5f;

    [Header("Tentativas bloqueadas")]
    [SerializeField, Min(0.05f)]
    private float retryInterval = 0.25f;

    private float nextAllowedDangerousSpawnTime = 0f;


    public bool CanSpawn(bool isDangerous)
    {
        if (!isDangerous)
            return true;

        return Time.time >= nextAllowedDangerousSpawnTime;
    }

    public void RegisterSpawn(bool isDangerous)
    {
        if (!isDangerous)
            return;

        nextAllowedDangerousSpawnTime =
            Time.time + minDangerousSpawnInterval;
    }


    public float GetRetryInterval()
    {
        return retryInterval;
    }
}
