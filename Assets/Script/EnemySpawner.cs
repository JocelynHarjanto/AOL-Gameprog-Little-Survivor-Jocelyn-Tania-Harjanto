using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject ghostPrefab;
    public GameObject bugPrefab;
    public GameObject bookPrefab;

    public float spawnInterval = 2f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            int enemyCount = 1;

            int score = ScoreManager.Instance.score;

            if (score >= 200)
                enemyCount = 2;

            if (score >= 500)
                enemyCount = 4;

            if (score >= 1000)
                enemyCount = 5;

            for (int i = 0; i < enemyCount; i++)
            {
                SpawnEnemy();
            }

            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        GameObject enemyToSpawn;

        int score = ScoreManager.Instance.score;

        if (score < 200)
        {
            enemyToSpawn = ghostPrefab;
        }
        else if (score < 500)
        {
            enemyToSpawn =
                Random.value < 0.7f ? ghostPrefab : bugPrefab;
        }
        else
        {
            float roll = Random.value;

            if (roll < 0.5f)
                enemyToSpawn = ghostPrefab;
            else if (roll < 0.8f)
                enemyToSpawn = bugPrefab;
            else
                enemyToSpawn = bookPrefab;
        }

        Instantiate(
            enemyToSpawn,
            GetSpawnPosition(),
            Quaternion.identity
        );
    }

    Vector2 GetSpawnPosition()
    {
        Camera cam = Camera.main;

        float height = cam.orthographicSize;
        float width = height * cam.aspect;

        Vector3 camPos = cam.transform.position;

        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0: // Top
                return new Vector2(
                    Random.Range(camPos.x - width, camPos.x + width),
                    camPos.y + height + 2f
                );

            case 1: // Bottom
                return new Vector2(
                    Random.Range(camPos.x - width, camPos.x + width),
                    camPos.y - height - 2f
                );

            case 2: // Left
                return new Vector2(
                    camPos.x - width - 2f,
                    Random.Range(camPos.y - height, camPos.y + height)
                );

            default: // Right
                return new Vector2(
                    camPos.x + width + 2f,
                    Random.Range(camPos.y - height, camPos.y + height)
                );
        }
    }
}
