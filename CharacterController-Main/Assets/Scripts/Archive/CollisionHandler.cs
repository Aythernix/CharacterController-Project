using UnityEngine;

namespace PlayerSystem
{
    public class CollisionHandler : PlayerSpoke
    {
        [SerializeField] private float _groundedDebounceTime = 0.1f;
        [SerializeField, Range(0f, 1f)] private float _minSurfaceDot = 0.5f;

        private float _lastGroundContactTime = float.NegativeInfinity;
        private Vector3 _groundNormal = Vector3.up;
        private bool _touchedGround;
        private bool _touchedCeiling;

        private void OnCollisionStay(Collision collision)
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                Vector3 normal = collision.GetContact(i).normal;
                float upDot = Vector3.Dot(normal, Vector3.up);

                if (upDot > _minSurfaceDot && playerHub.CurrentVelocity.y <= 0.1f)
                {
                    _touchedGround = true;
                    _groundNormal = normal;
                }
                else if (upDot < -_minSurfaceDot)
                {
                    _touchedCeiling = true;
                    Debug.Log("Head Bonked");
                }
            }       
        }

        private void FixedUpdate()
        {
            if (_touchedGround) _lastGroundContactTime = Time.time;

            bool grounded = Time.time - _lastGroundContactTime <= _groundedDebounceTime;
            playerHub.IsGrounded = grounded;
            if ( grounded )
            {
                playerHub.GroundNormal = _groundNormal;
                playerHub.IsHeadBonked = _touchedCeiling;

                _touchedCeiling = false;
                _touchedGround = false;
            }
        }
    }
    
}
