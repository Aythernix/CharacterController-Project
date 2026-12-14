using UnityEngine;

namespace PlayerSystem
{
    [RequireComponent(typeof(PlayerHub))]
    public abstract class PlayerSpoke : MonoBehaviour
    {
        protected PlayerHub playerHub { get; private set; }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected virtual void Awake()
        {
            playerHub = GetComponent<PlayerHub>();
        }

        protected virtual void OnEnable()
        {
            SubscribeEvents();
        }


        protected virtual void OnDisable()
        {
            UnsubscribeEvents();
        }

        protected virtual void SubscribeEvents() { }
        protected virtual void UnsubscribeEvents() { }
    }
}
