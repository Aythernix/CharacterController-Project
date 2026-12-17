using UnityEngine;
using UnityEngine.InputSystem;
using Vertx.Debugging;
#if UNITY_EDITOR
using Physics = Vertx.Debugging.DrawPhysics;
#endif
namespace PlayerSystem
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : PlayerSpoke
    {
        // Serialized Fields
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _jumpSpeed = 5f;
        [SerializeField] private float _gravity = -9.81f;
        [SerializeField] private float _fallMultiplier = 2f;
        [SerializeField] private float _terminalVelocity = -20f;

        // Internal Fields
        private Rigidbody _rb;




        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Awake()
        {
            base.Awake();
            _rb = GetComponent<Rigidbody>();
            playerHub.VelocityGetter = () => _rb.linearVelocity;
        }

        protected override void SubscribeEvents()
        {
            playerHub.OnJumpPressed += Jump;
        }

        protected override void UnsubscribeEvents()
        {
            playerHub.OnJumpPressed -= Jump;
        }

        private void FixedUpdate()
        {
           applyMovement();
        }

        // Calculates gravity and updates the player's vertical velocity
        private float CalculateGravity(float y)
        {
            if (playerHub.IsHeadBonked && y > 0)
            {
                y = 0f; // Stop upward movement if head bonked
            }

            float gravityMultiplier = (y < 0) ? _fallMultiplier : 1f;
            y += _gravity * gravityMultiplier * Time.fixedDeltaTime;
            return Mathf.Max(y, _terminalVelocity); // Clamp to terminal velocity
        }

        private void applyMovement()
        {
            Vector3 vel = _rb.linearVelocity;
            vel.y = CalculateGravity(vel.y);

            Vector3 input = playerHub.CurrentMoveInput;
            vel.x = input.x * _moveSpeed;
            vel.z = input.z * _moveSpeed;

            _rb.linearVelocity = vel;
        }

        private void Jump()
        {
            if (playerHub.IsGrounded)
            {
                var vel = _rb.linearVelocity;
                vel.y = _jumpSpeed;
                _rb.linearVelocity = vel;
            }
        }

    }
}
