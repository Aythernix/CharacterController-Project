using UnityEngine;

namespace PlayerSystem
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : PlayerSpoke
    {

        [SerializeField]
        private CharacterController _controller;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }
        
        // Update is called once per frame
        void Update()
        {

        }
        
        protected override void SubscribeEvents()
        {
            playerHub.OnJumpPressed += Jump;
        }

        protected override void UnsubscribeEvents()
        {
            playerHub.OnJumpPressed -= Jump;
        }


        private void Jump()
        {

        }
    }
}
