using UnityEngine;
using UnityEngine.UI;
using System.Collections; // Coroutine 사용을 위해 추가

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Core Gameplay")]
    public Ball ball;

    [Header("UI")]
    public Text coinsText;
    public Text attackLevelText;
    public GameObject levelClearedUI; // 레벨 클리어 시 보여줄 UI 오브젝트

    [Header("Level Management")]
    public LevelData[] levels;
    public GameObject brickPrefabHp1;
    public GameObject brickPrefabHp2;
    public GameObject brickPrefabHp3;

    private int coins = 0;
    private int attackLevel = 1;
    private int currentLevel = 0;
    private int bricksOnScreen = 0;
    private Transform brickContainer;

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
        brickContainer = new GameObject("BrickContainer").transform;
        LoadLevel(currentLevel);
        UpdateUI();
    }

    public void LoadLevel(int levelIndex)
    {
        // 이전 레벨 벽돌 삭제
        foreach (Transform child in brickContainer)
        {
            Destroy(child.gameObject);
        }
        bricksOnScreen = 0;

        if (levelIndex >= levels.Length)
        {
            Debug.Log("모든 레벨 클리어!");
            // 게임 클리어 로직 (예: 게임 클리어 화면 표시)
            return;
        }

        LevelData level = levels[levelIndex];

        // 벽돌 배치 시작 위치와 간격 설정 (화면과 벽돌 크기에 맞게 조절 필요)
        Vector2 startPosition = new Vector2(-2.5f, 4f);
        float brickWidth = 0.7f;
        float brickHeight = 0.4f;

        for (int y = 0; y < level.layout.Length; y++)
        {
            string row = level.layout[y];
            for (int x = 0; x < row.Length; x++)
            {
                char blockType = row[x];
                GameObject prefabToSpawn = null;

                switch (blockType)
                {
                    case '1': prefabToSpawn = brickPrefabHp1; break;
                    case '2': prefabToSpawn = brickPrefabHp2; break;
                    case '3': prefabToSpawn = brickPrefabHp3; break;
                }

                if (prefabToSpawn != null)
                {
                    Vector2 spawnPosition = startPosition + new Vector2(x * brickWidth, -y * brickHeight);
                    Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity, brickContainer);
                    bricksOnScreen++;
                }
            }
        }
    }

    public void OnBrickDestroyed()
    {
        bricksOnScreen--;
        if (bricksOnScreen <= 0)
        {
            StartCoroutine(LevelClearedSequence());
        }
    }

    private IEnumerator LevelClearedSequence()
    {
        // 공을 잠시 멈추거나 하는 로직을 여기에 추가할 수 있습니다.
        if (levelClearedUI != null) levelClearedUI.SetActive(true);

        yield return new WaitForSeconds(2f); // 2초간 대기

        if (levelClearedUI != null) levelClearedUI.SetActive(false);

        currentLevel++;
        LoadLevel(currentLevel);
        // 공을 리셋하는 로직도 필요할 수 있습니다. ball.ResetPosition();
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
