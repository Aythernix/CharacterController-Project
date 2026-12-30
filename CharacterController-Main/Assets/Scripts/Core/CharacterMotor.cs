using UnityEngine;

public abstract class CharacterMotor : CharacterModule
{
    public override void FixedTick(float fixedDeltaTime)
    {
        base.FixedTick(fixedDeltaTime);

        CheckGround();
        CheckEdge();
    }

    public Vector3 Velocity { get; protected set; }
    public bool IsGrounded { get; protected set; }
    public Vector3 GroundNormal { get; protected set; } 
    public bool IsOnEdge { get; protected set; } 

    public abstract void SetTargetVelocity(Vector3 target, float acceleration);
    public abstract void SetFacing(Vector3 direction, float turnSpeed);
    public abstract void SetInstantVelocity(Vector3 velocity);
    public abstract void AddImpulse(Vector3 impulse);
    public abstract void SetGravityEnabled(bool enabled);

    protected abstract void CheckGround();
    protected abstract void CheckEdge();
}
