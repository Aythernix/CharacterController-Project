using System;
using UnityEngine;

namespace PlayerSystem
{
    public class PlayerHub : MonoBehaviour
    {
        // Default States
        [SerializeField] private float _maxHealth = 100f;

        // Runtime States
        private float _currentHealth;

        // Calls on health changed every time health value changes

        /// <summary>
        /// Gets or sets the current health.
        /// </summary>
        /// <remarks>The value is clamped between zero and the maximum health. Assigning a value that
        /// differs from the current health invokes the health-changed callback.</remarks>
        public float CurrentHealth
        {
            get => _currentHealth;
            set
            {
                float clamped = Mathf.Clamp(value, 0f, _maxHealth);
                if (!Mathf.Approximately(clamped, _currentHealth))
                {
                    _currentHealth = clamped;
                    OnHealthChange?.Invoke(_currentHealth, _maxHealth);
                }
            }
        }
        
        /// <summary>
        /// Gets or sets the function that provides the current velocity.
        /// </summary>
        public Func<Vector3> VelocityGetter { get; set; }
        /// <summary>
        /// Gets the current velocity, or <see cref="Vector3.zero"/> if no velocity getter is configured.
        /// </summary>
        public Vector3 CurrentVelocity => VelocityGetter != null ? VelocityGetter() : Vector3.zero;
        /// <summary>
        /// Gets or sets the current movement input.
        /// </summary>
        public Vector3 CurrentMoveInput { get; set; }
        /// <summary>
        /// Gets or sets whether the character is grounded.
        /// </summary>
        public bool IsGrounded { get; set; }
        /// <summary>
        /// Gets or sets the normal of the ground surface.
        /// </summary>
        public Vector3 GroundNormal { get; set; }
        /// <summary>
        /// Gets or sets whether the character's hit their head on a ceiling or obstacle above them.
        /// </summary>
        public bool IsHeadBonked { get; set; }

        // Events

        // Movement Events

        /// <summary>
        /// Occurs when the jump button is pressed.
        /// </summary>
        public event Action OnJumpPressed;
        public void triggerPlayerJump()
        {
            OnJumpPressed?.Invoke();
        }

        // Health Events

        /// <summary>
        /// Occurs when the health value changes.
        /// param name="currentHealth">The current health value.</param>
        /// <param name="maxHealth">The maximum health value.</param>
        /// </summary>
        public event Action<float, float> OnHealthChange;

    }
}

