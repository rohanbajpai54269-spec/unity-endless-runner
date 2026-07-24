using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;

    public float spawnInterval = 2f;
    public float spawnDistance = 30f;

    private float timer;

    // Three lane positions
    private float[] lanes = { -2.5f, 0f, 2.5f };

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCoin();
            timer = 0f;
        }
    }

    void SpawnCoin()
    {
        float laneX = lanes[Random.Range(0, lanes.Length)];

        Vector3 spawnPosition = new Vector3(
            laneX,
            1f,
            transform.position.z + spawnDistance
        );

        Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
    }
}