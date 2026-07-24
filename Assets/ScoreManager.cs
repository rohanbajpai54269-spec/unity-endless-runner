using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public Transform player;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI coinText;

    private int coins = 0;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        coinText.text = "Coins: 0";
    }

    void Update()
    {
        int score = Mathf.FloorToInt(player.position.z);

        scoreText.text = "Score: " + score;
    }

    public void AddCoin()
    {
        coins++;
        coinText.text = "Coins: " + coins;
    }
}