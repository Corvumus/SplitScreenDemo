using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerAttackController))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerJumping))]
public class PlayerInputController : MonoBehaviour
{
    private bool IsCanMove => !attackController.IsAttacking;
    private bool IsCanAttack => !jumping.IsJumping && !attackController.IsAttacking;
    private bool IsCanJump => !jumping.IsJumping && !attackController.IsAttacking;

    private PlayerAttackController attackController;
    private PlayerMovement movement;
    private PlayerJumping jumping;

    void Awake()
    {
        attackController = GetComponent<PlayerAttackController>();
        movement = GetComponent<PlayerMovement>();
        jumping = GetComponent<PlayerJumping>();
    }

    public void JumpIA_performed(InputAction.CallbackContext context)
    {
        if (IsCanJump && context.performed)
            jumping.Jump();
    }

    public void AttackIA_performed(InputAction.CallbackContext context)
    {
        if (IsCanAttack && context.performed)
        {
            movement.Stop();
            attackController.Attack();
        }
    }

    void FixedUpdate()
    {
        if (!IsCanMove) return;

        movement.Move();
    }
}
