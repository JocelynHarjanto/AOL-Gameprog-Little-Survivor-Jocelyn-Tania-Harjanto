using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    public GameObject[] powerUps;

    public float spawnInterval = 15f;

    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    void Start()
    {
        InvokeRepeating(
            nameof(SpawnPowerUp),
            spawnInterval,
            spawnInterval
        );
    }

    void SpawnPowerUp()
    {
        int randomPower =
            Random.Range(0, powerUps.Length);

        float randomX =
            Random.Range(minX, maxX);

        float randomY =
            Random.Range(minY, maxY);

        Vector2 spawnPos =
            new Vector2(randomX, randomY);

        Instantiate(
            powerUps[randomPower],
            spawnPos,
            Quaternion.identity
        );
    }
}
