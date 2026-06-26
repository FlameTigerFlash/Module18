using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerMove _movement;
    [SerializeField] private JumpAbility _jumpAbility;
    [SerializeField] private LookRotate _lookRotate;
    [SerializeField] private ShootAbility _shootAbility;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDestroy()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 direction = context.ReadValue<Vector2>();
        _movement.Move(direction);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            _jumpAbility.TryJump();
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        Vector2 direction = context.ReadValue<Vector2>();
        _lookRotate.SetLookInput(direction);
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _shootAbility.SetShooting(true);
        }
        else if (context.canceled)
        {
            _shootAbility.SetShooting(false);
        }
    }
}
