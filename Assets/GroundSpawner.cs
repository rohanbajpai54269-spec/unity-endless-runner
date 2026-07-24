using UnityEngine;

public class GroundSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject groundPrefab;
    public Transform player;
    public float groundLength = 100f;
    public float laneDistance = 2f;

    private float spawnZ = 0f;

    void Start()
    {
        for (int i = 0; i < 6; i++)
        {
            SpawnGround();
        }
    }

    void Update()
    {
        if (player.position.z + (groundLength * 5) > spawnZ)
        {
            SpawnGround();
        }
    }

    void SpawnGround()
    {
        Instantiate(groundPrefab, new Vector3(0, 0, spawnZ), Quaternion.identity);

        if (Random.value > 0.25f)
        {
            SpawnObstacle(spawnZ);
        }

        spawnZ += groundLength;
    }

    void SpawnObstacle(float zPos)
    {
        int randomLane = Random.Range(0, 3);
        float laneX = (randomLane - 1) * laneDistance;

        float offsetZ = Random.Range(5f, groundLength - 5f);

        Vector3 pos = new Vector3(laneX, 1, zPos + offsetZ);

        Instantiate(obstaclePrefab, pos, Quaternion.identity);
    }
}