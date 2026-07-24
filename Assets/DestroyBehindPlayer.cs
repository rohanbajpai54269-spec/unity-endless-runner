using UnityEngine;

public class DestroyBehindPlayer : MonoBehaviour
{
    private Transform player;
    public float distanceBehind = 30f;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        if (player.position.z - transform.position.z > distanceBehind)
        {
            Destroy(gameObject);
        }
    }
}