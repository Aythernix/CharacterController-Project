using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputSource : CharacterModule
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _jumpAction;

    [Header("Ability Tags")]
    [SerializeField] private GameplayTag _jumpTag;

    private CharacterContext _context;
    private bool _subscribed;

    public override void Initialize(CharacterContext context)
    {
        _context = context;

        if (isActiveAndEnabled)
            SubscribeInput();
    }

    private void OnEnable()
    {
        SubscribeInput();
    }

    private void OnDisable()
    {
        UnsubscribeInput();
    }

    private void SubscribeInput()
    {
        // OnEnable may run before the root initializes this module.
        if (_context == null || _subscribed)
            return;

        _moveAction.action.performed += OnMove;
        _moveAction.action.canceled += OnMove;
        _jumpAction.action.performed += OnJump;
        _jumpAction.action.canceled += OnJump;

        _moveAction.action.Enable();
        _jumpAction.action.Enable();

        _subscribed = true;
    }

    private void UnsubscribeInput()
    {
        if (!_subscribed) return;

        _moveAction.action.performed -= OnMove;
        _moveAction.action.canceled -= OnMove;
        _jumpAction.action.performed -= OnJump;
        _jumpAction.action.performed -= OnJump;

        _moveAction.action.Disable();
        _jumpAction.action.Disable();

        _subscribed = false;
    }

    private void OnMove(InputAction.CallbackContext callback)
    {
        _context.Input.SetMove(callback.ReadValue<Vector2>());
    }

    private void OnJump(InputAction.CallbackContext callback)
    {
        if (callback.performed)
        {
            _context.Input.SetHeld(_jumpTag, isHeld: true);
        }
        else if (callback.canceled)
        {
            _context.Input.SetHeld(_jumpTag, isHeld:  false);
        }
    }

    
}