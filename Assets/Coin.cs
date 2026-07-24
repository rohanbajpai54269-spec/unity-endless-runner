using UnityEngine;

public class Coin : MonoBehaviour
{
    public Transform player;

    void Update()
    {
        if (player == null)
            return;

        if (transform.position.z < player.position.z - 20f)
        {
            Destroy(gameObject);
        }
    }
}