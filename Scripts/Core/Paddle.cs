using UnityEngine;

public class Paddle : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        moveInput = new Vector2(moveX, 0);
    }

    void FixedUpdate()
    {
        rb.velocity = moveInput * speed;
    }
}
