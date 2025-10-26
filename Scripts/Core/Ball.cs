using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 5f;
    public int attackDamage = 1;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.down * speed;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Brick"))
        {
            col.gameObject.GetComponent<Brick>().TakeDamage(attackDamage);
        }
    }

    public void IncreaseDamage(int amount)
    {
        attackDamage += amount;
    }

    public void IncreaseSpeed(float amount)
    {
        speed += amount;
        rb.velocity = rb.velocity.normalized * speed;
    }
}
