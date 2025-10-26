using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // 이 메서드는 PlayerInput 컴포넌트에 의해 호출됩니다.
    // 사용 방법:
    // 1. Unity 에디터에서 "Input Actions" 에셋을 생성합니다.
    // 2. "Move"라는 이름의 액션(Action)을 만들고, 2D Vector 타입으로 설정합니다 (예: 키보드의 A/D 또는 좌우 화살표 키).
    // 3. Paddle 게임 오브젝트에 "PlayerInput" 컴포넌트를 추가하고, 생성한 Input Actions 에셋을 할당합니다.
    // 4. PlayerInput 컴포넌트의 "Behavior"를 "Send Messages"로 설정하면, 이 OnMove 메서드가 자동으로 호출됩니다.
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        // 패들은 좌우로만 움직여야 하므로, 입력값의 x 컴포넌트만 사용합니다.
        rb.velocity = new Vector2(moveInput.x * speed, 0f);
    }
}
