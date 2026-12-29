

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;



// Ability Binds
[System.Serializable]
public struct AbilityBinding
{
    public GameplayTag tag;
    public InputActionReference inputAction;
}

// Input Data
public class CharacterInputData
{
    public Vector2 Move;
    public Vector2 Look;

    private readonly HashSet<GameplayTag> _held = new();
    private readonly HashSet<GameplayTag> _pressedFrame = new();
    private readonly HashSet<GameplayTag> _pressedFixed = new();
    private readonly HashSet<GameplayTag> _releasedFrame = new();
    private readonly HashSet<GameplayTag> _releasedFixed = new();

    public void SetHeld(GameplayTag action, bool isHeld)
    {
        if (action == null) return;

        if (isHeld) _held.Add(action);
        else _held.Remove(action);
    }

    public void Trigger(GameplayTag action)
    {
        if (action == null) return;

        _pressedFixed.Add(action);
        _pressedFrame.Add(action);
    }

    public bool IsHeld(GameplayTag action) => _held.Contains(action);
    public bool WasPressedFrame(GameplayTag action) => _pressedFrame.Contains(action);
    public bool WasReleasedFrame(GameplayTag action) => _releasedFrame.Contains(action);
    public bool WasPressedFixed(GameplayTag action) => _pressedFixed.Contains(action);
    public bool WasReleasedFixed(GameplayTag action) => _releasedFixed.Contains(action);

    public void ClearOneShotFrame() => _pressedFrame.Clear();
    public void ClearOneShotFixed() => _pressedFixed.Clear();

    // Resets inputs if character gets disabled
    public void ClearAll()
    {
        _held.Clear();
        _pressedFrame.Clear();
        _pressedFixed.Clear();
        _releasedFrame.Clear();
        _releasedFixed.Clear();
        Move = Vector2.zero;
        Look = Vector2.zero;
    }
}

// Brain
public interface ICharacterBrain
{
    void Initialize(CharacterContext ctx);
    void EarlyTick(float deltaTime);
    void Tick(float deltaTime);
    void LateTick(float deltaTime);
    void FixedTick(float FixedDeltaTime);

    CharacterInputData CurrentInput { get; }
}

public interface ICharacterMotor
{
    void Intialize();
    void FixedStep(float fixedDeltaTime);

    Vector3 Velocity { get; }
    bool IsGrounded { get; }
    Vector3 GroundNormal { get; }
    bool isOnEdge { get; }

    void SetTargetVelocity(Vector3 target, float acceleration);
    void SetFacing(Vector3 direction, float turnSpeed);

    void SetInstantVelocity(Vector3 velocity);
    void AddImpulse(Vector3 impulse);
    void SetGravityEnabled(bool enabled);
}

public interface ICharacterAbility
{
    void Initialize(CharacterContext ctx);
    void EarlyTick(float deltaTime);
    void Tick(float deltaTime);
    void LateTick(float deltaTime);
    void FixedTick(float fixedDeltaTime);

    GameplayTag ActionTag { get; }
    GameplayTag StartEvent { get; }
    GameplayTag EndEvent { get; }
    int Priority { get; }
    bool IsActive { get; }

    bool BlocksLowerPriority { get; }

    void TryStartAbility();
    void CancelAbility();
    void ResetAbility();

}