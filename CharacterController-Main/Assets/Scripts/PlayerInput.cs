using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerSystem
{
    public class PlayerInput : PlayerSpoke
    {
        [Header("Input Actions")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _jumpAction;

        protected override void OnEnable()
        {
            base.OnEnable();

            // Enable the input actions when the script is enabled
            _moveAction.action.Enable();
            _jumpAction.action.Enable();
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            // Disable the input actions when the script is disabled
            _moveAction.action.Disable();
            _jumpAction.action.Disable();
        }

        #region Event Subscription
        protected override void SubscribeEvents()
        {
            _moveAction.action.performed += OnMovePerformed;
            _moveAction.action.canceled += OnMoveCanceled;
            _jumpAction.action.performed += OnJumpPerformed;
        }

        protected override void UnsubscribeEvents()
        {
            _moveAction.action.performed -= OnMovePerformed;
            _moveAction.action.canceled -= OnMoveCanceled;
            _jumpAction.action.performed -= OnJumpPerformed;
        }
        #endregion

        private void OnMovePerformed(InputAction.CallbackContext context)
        {
            Vector2 moveInput = context.ReadValue<Vector2>();
            playerHub.CurrentMoveInput = new Vector3(moveInput.x, 0f, moveInput.y);
        }

        private void OnMoveCanceled(InputAction.CallbackContext context)
        {
            playerHub.CurrentMoveInput = Vector3.zero;
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            playerHub.triggerPlayerJump();
        }


    }
}
