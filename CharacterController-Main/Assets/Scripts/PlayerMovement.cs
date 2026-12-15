using UnityEngine;
using UnityEngine.InputSystem;
using Vertx.Debugging;
#if UNITY_EDITOR
using Physics = Vertx.Debugging.DrawPhysics;
#endif
namespace PlayerSystem
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : PlayerSpoke
    {
        // Serialized Fields
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _jumpForce = 10f;
        [SerializeField] private float _gravity = -9.81f;
        [SerializeField] private float _fallMultiplier = 2f;
        [SerializeField] private float _terminalVelocity = -20f;

        // Internal Fields
        private CharacterController _controller;
        



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _controller = GetComponent<CharacterController>();
        }
        
        // Update is called once per frame
        void Update()
        {
            playerHub.IsGrounded = _controller.isGrounded;
            CalculateGravity();
            applyMovement();
        }
        
        protected override void SubscribeEvents()
        {
            playerHub.OnJumpPressed += Jump;
        }

        protected override void UnsubscribeEvents()
        {
            playerHub.OnJumpPressed -= Jump;
        }

        // Calculates gravity and updates the player's vertical velocity
        private void CalculateGravity()
        {
            var velocity = playerHub.CurrentVelocity;

            if (playerHub.IsGrounded && velocity.y < 0)
            {
                velocity.y = -2f; // Small negative value to keep the player grounded 
            }
            else
            {
               float gravityMultiplier = (velocity.y < 0) ? _fallMultiplier : 1f;

                velocity.y += _gravity *  gravityMultiplier * Time.deltaTime;
                velocity.y = Mathf.Max(velocity.y, _terminalVelocity); // Clamp to terminal velocity
            }

            if ((_controller.collisionFlags & CollisionFlags.Above) != 0 && velocity.y > 0)
            {
                velocity.y = 0f;
            }

            playerHub.CurrentVelocity = velocity;
        }


        private void applyMovement()
        {

            Vector3 finalMove = playerHub.CurrentMoveInput * _moveSpeed + playerHub.CurrentVelocity;
            _controller.Move(finalMove * Time.deltaTime);
        }

        private void Jump()
        {
            if (playerHub.IsGrounded)
            {
                var velocity = playerHub.CurrentVelocity;
                velocity.y = _jumpForce;
                playerHub.CurrentVelocity = velocity;
            }
        }
    }
}
