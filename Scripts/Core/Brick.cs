using UnityEngine;
using UnityEngine.UI; // UI Text를 사용하기 위해 필요합니다. (성능이 더 좋은 TextMeshPro 사용을 권장합니다)

public class Brick : MonoBehaviour
{
    public int health = 1;
    public int value = 1;
    public Text healthText; // 벽돌의 체력을 표시할 Text 컴포넌트를 여기에 연결해주세요.

    private Coroutine poisonCoroutine;

    // 사용 방법:
    // 1. Unity 에디터에서 Brick 프리팹(또는 게임 오브젝트)에 자식(Child)으로 UI -> Text 오브젝트를 추가합니다.
    // 2. 생성된 Text 오브젝트의 위치와 크기를 벽돌 중앙에 맞게 조절합니다.
    // 3. Brick 오브젝트의 Inspector 창에서 'Health Text' 필드에 방금 만든 Text 오브젝트를 끌어다 놓습니다.

    void Start()
    {
        UpdateHealthText(); // 게임 시작 시 체력 텍스트 초기화
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        UpdateHealthText(); // 체력이 변경될 때마다 텍스트 업데이트

        if (health <= 0)
        {
            if (poisonCoroutine != null)
            {
                StopCoroutine(poisonCoroutine);
            }
            GameManager.Instance.OnBrickDestroyed(); // GameManager에게 벽돌 파괴를 알립니다.
            GameManager.Instance.AddCoins(value);
            Destroy(gameObject);
        }
    }

    public void ApplyPoison(int poisonDamage, float duration)
    {
        if (poisonCoroutine != null)
        {
            StopCoroutine(poisonCoroutine);
        }
        poisonCoroutine = StartCoroutine(PoisonEffect(poisonDamage, duration));
    }

    private System.Collections.IEnumerator PoisonEffect(int poisonDamage, float duration)
    {
        float timer = 0;
        while (timer < duration)
        {
            // 체력이 0 이하가 되면 코루틴 중지
            if (health <= 0) yield break;
            TakeDamage(poisonDamage);
            yield return new WaitForSeconds(1f);
            timer++;
        }
        poisonCoroutine = null;
    }

    // 체력 텍스트를 업데이트하는 함수
    void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = health.ToString();
        }
    }
}
