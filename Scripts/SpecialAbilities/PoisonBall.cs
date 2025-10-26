using UnityEngine;

public class PoisonBall : MonoBehaviour
{
    public int poisonDamage = 1;
    public float poisonDuration = 3f;

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Brick"))
        {
            col.gameObject.GetComponent<Brick>().ApplyPoison(poisonDamage, poisonDuration);
        }
    }
}
