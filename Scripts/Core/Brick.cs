using UnityEngine;

public class Brick : MonoBehaviour
{
    public int health = 1;
    public int value = 1;

    private Coroutine poisonCoroutine;

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            if (poisonCoroutine != null)
            {
                StopCoroutine(poisonCoroutine);
            }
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
            TakeDamage(poisonDamage);
            yield return new WaitForSeconds(1f);
            timer++;
        }
        poisonCoroutine = null;
    }
}
