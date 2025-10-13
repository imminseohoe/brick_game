using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Ball ball;
    public Text coinsText;
    public Text attackLevelText;

    private int coins = 0;
    private int attackLevel = 1;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateUI();
    }

    public void UpgradeAttack()
    {
        if (coins >= 10) // Example cost
        {
            coins -= 10;
            attackLevel++;
            ball.IncreaseDamage(1);
            UpdateUI();
        }
    }

    public void UpgradeSpeed()
    {
        if (coins >= 10) // Example cost
        {
            coins -= 10;
            ball.IncreaseSpeed(1f);
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        coinsText.text = "Coins: " + coins;
        attackLevelText.text = "ATK: " + attackLevel;
    }
}
