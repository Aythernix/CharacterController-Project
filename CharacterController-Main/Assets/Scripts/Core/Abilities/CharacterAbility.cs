using UnityEngine;

public abstract class CharacterAbility : CharacterModule
{
    GameplayTag ActionTag { get; }
    GameplayTag StartEvent { get; }
    GameplayTag EndEvent { get; }
    int Priority { get; }
    bool IsActive { get; }

    [SerializeField] private bool blocksLowerPriority;
    public bool BlocksLowerPriority { get { return blocksLowerPriority; } }

    public abstract void TryStartAbility();
    public abstract void CancelAbility();
    public abstract void ResetAbility();
}
