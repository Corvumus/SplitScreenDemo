using UnityEngine;
using static UnityEngine.InputSystem.InputAction;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;

    private Rigidbody2D rigidbody2D;
    private float moveDirection;

    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    public void MoveRead(CallbackContext context)
    {
        moveDirection = context.ReadValue<float>();
    }

    public void Move()
    {
        float horizontalVelocity = moveDirection * speed;
        rigidbody2D.linearVelocityX = horizontalVelocity;
    }

    public void Stop() => rigidbody2D.linearVelocityX = 0;
}
