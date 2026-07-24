using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float jumpForce = 5f;
    private bool isGrounded = true;
    private Rigidbody rb;
    public float forwardSpeed = 5f;
    public float laneDistance = 2f;
    public float laneChangeSpeed = 10f;

    private int desiredLane = 1; // 0 = left, 1 = middle, 2 = right

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            desiredLane--;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            desiredLane++;
        }

        desiredLane = Mathf.Clamp(desiredLane, 0, 2);
    }

    void FixedUpdate()
    {
        Vector3 forwardMove = Vector3.forward * forwardSpeed * Time.fixedDeltaTime;

        float targetX = (desiredLane - 1) * laneDistance;
        Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);

        Vector3 newPosition = Vector3.Lerp(transform.position, targetPosition, laneChangeSpeed * Time.fixedDeltaTime);

        transform.position = new Vector3(newPosition.x, transform.position.y, transform.position.z) + forwardMove;
    }


    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over!");
            Time.timeScale = 0f;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            Debug.Log("Coin Collected!");

            ScoreManager.Instance.AddCoin();

            Destroy(other.gameObject);
        }
    }
}