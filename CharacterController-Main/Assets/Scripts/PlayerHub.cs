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
        public float CurrentHealth
        {
            get => _currentHealth;
            set
            {
                _currentHealth = Mathf.Clamp(value, 0, _maxHealth);
                if (value != CurrentHealth)
                {
                    OnHealthChange?.Invoke(value, _maxHealth);
                }
            }
        }
        public Vector3 CurrentVelocity { get; set; }
        public Vector3 CurrentMoveInput { get; set; }
        public bool isGrounded { get; set; }

        // events

        // Movement Events
        public event Action OnJumpPressed;
        public void triggerPlayerJump()
        {
            OnJumpPressed?.Invoke();
        }

        // Health Events

        /// <summary>
        /// Raised whenever the player's health changes.
        /// </summary>
        /// <param name="currentHealth">The player's current health.</param>
        /// <param name="maxHealth">The player's maximum health.</param>
        public delegate void HealthChangedDelegate(float currentHealth, float maxHealth);

        /// <summary>
        /// Raised after the player's health changes.
        /// <para>Parameters: <c>currentHealth</c>, <c>maxHealth</c>.</para>
        /// </summary>
        public event HealthChangedDelegate OnHealthChange;
    }
}

