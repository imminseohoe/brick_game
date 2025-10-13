using UnityEngine;

public class BombBall : MonoBehaviour
{
    public float explosionRadius = 2f;
    public int splashDamage = 1;

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Brick"))
        {
            Explode();
            Destroy(gameObject);
        }
    }

    void Explode()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in colliders)
        {
            if (hit.CompareTag("Brick"))
            {
                hit.GetComponent<Brick>().TakeDamage(splashDamage);
            }
        }
    }
}
