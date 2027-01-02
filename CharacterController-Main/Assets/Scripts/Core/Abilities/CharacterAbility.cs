using System.Collections.Generic;
using UnityEngine;
public enum AbilityTriggerMode
{
    OnPressed,  // Fires once when ActionTag is pressed (e.g., Jump, Dash)
    WhileHeld,  // Active as long as ActionTag is held (e.g., Sprint, Crouch, Aim)
    Passive     // Always tries to run when state conditions are met (e.g., Walk, Gravity)
}

public abstract class CharacterAbility : CharacterModule
{
    [Header("Activation & Input")]
    [SerializeField] private GameplayTag _actionTag;
    [SerializeField] private AbilityTriggerMode _triggerMode = AbilityTriggerMode.OnPressed;
    [SerializeField] private bool _blocksLowerPriority;

    [Header("State Tag Conditions")]
    [SerializeField] private GameplayTag _activeStateTag; // Added to Context while active
    [SerializeField] private List<GameplayTag> _requiredStates = new(); // Active tags needed for the ability to run
    [SerializeField] private List<GameplayTag> _blockedStates = new(); // Tags that block this ability if active

    [Header("Events")]
    [SerializeField] private GameplayTag _startEvent;
    [SerializeField] private GameplayTag _endEvent;

    protected CharacterContext Context { get; private set; }
    public bool IsActive { get; private set; }

    public GameplayTag ActionTag => _actionTag;
    public AbilityTriggerMode TriggerMode => _triggerMode;
    public bool BlocksLowerPriority => _blocksLowerPriority;

    public override void Initialize(CharacterContext context)
    {
        Context = context;
    }

    /// <summary>
    /// Checks state tag prerequisites plus any custom ability logic (like cooldowns or stamina).
    /// </summary>
    public virtual bool CanActivate()
    {
        for (int i = 0; i < _requiredStates.Count; i++)
        {
            if (!Context.HasState(_requiredStates[i])) return false;
        }

        for (int i = 0; i < _blockedStates.Count; i++)
        {
            if (Context.HasState(_blockedStates[i])) return false;
        }

        return true;
    }

    public void StartAbility()
    {
        if (IsActive) return;

        IsActive = true;
        if (_activeStateTag != null) Context.AddState(_activeStateTag);
        if (_startEvent != null) Context.RaiseEvent(_startEvent);

        OnAbilityStarted();
    }

    public void EndAbility()
    {
        if (!IsActive) return;

        IsActive = false;
        if (_activeStateTag != null) Context.RemoveState(_activeStateTag);
        if (_endEvent != null) Context.RaiseEvent(_endEvent);

        OnAbilityEnded();
    }

    protected virtual void OnAbilityStarted() { }
    protected virtual void OnAbilityEnded() { }
    public virtual void CancelAbility() => EndAbility();

    public void EvaluateState(CharacterInputData input)
    {
        switch (_triggerMode)
        {
            case AbilityTriggerMode.OnPressed:
                if (!IsActive && _actionTag != null && input.WasPressedFixed(_actionTag) && CanActivate())
                {
                    StartAbility();
                }
                else if (IsActive && !CanActivate())
                {
                    CancelAbility();
                }
                break;

            case AbilityTriggerMode.WhileHeld:
                bool isHeld = _actionTag != null && input.IsHeld(_actionTag);
                if (!IsActive && isHeld && CanActivate())
                {
                    StartAbility();
                }
                else if (IsActive && (!isHeld || !CanActivate()))
                {
                    EndAbility();
                }
                break;

            case AbilityTriggerMode.Passive:
                if (!IsActive && CanActivate())
                {
                    StartAbility();
                }
                else if (IsActive && !CanActivate())
                {
                    EndAbility();
                }
                break;
        }
    }

}
