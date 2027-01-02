using System;
using System.Collections.Generic;
using UnityEngine;

// [RequireComponent (typeof(CharacterMotor))]
public class CharacterContext : MonoBehaviour
{
    // --------- Refrences --------------------------------------------
    public CharacterInputData Input { get; private set; } = new();
    public CharacterMotor Motor { get; private set; }

    private void Awake()
    {
        Motor = GetComponent<CharacterMotor>();
    }

    // --------- Event Bus --------------------------------------------
    private readonly Dictionary<GameplayTag, Action> _events = new();

    public void RaiseEvent(GameplayTag tag)
    {
        if (tag != null)
        {
            _events.TryGetValue(tag, out Action action);
            action?.Invoke();
        }
    }

    public void Subscribe(GameplayTag tag, Action listener)
    {
        if (tag == null || listener == null) return;

        _events.TryGetValue(tag, out Action existingListeners);
        _events[tag] = existingListeners + listener;
    }

    public void Unsubscribe(GameplayTag tag, Action listener)
    {
        if (tag == null || listener == null) return;

        if (_events.TryGetValue(tag, out Action existingListeners))
        {
            existingListeners -= listener;

            if (existingListeners == null)
            {
                _events.Remove(tag);
            }
            else
            {
                _events[tag] = existingListeners;
            }
        }
    }

    // --------- States --------------------------------------------
    private readonly HashSet<GameplayTag> _gameplayTags = new(16);
    // Source, Mult
    private readonly Dictionary<GameplayTag, float> _speedMultipliers = new(16);

    
    public bool IsGrounded { get; private set; }
    public Vector3 GroundNormal { get; private set; }
    public float SpeedMultiplier
    {
        get
        {
            float total = 1f;
            foreach (var mult in _speedMultipliers)
            {
                total *= mult.Value;
            }
            return total;
        }
    }

    public void AddMovementMultiplier(GameplayTag source, float multiplier)
    {
        if (source == null) return;
        _speedMultipliers[source] = multiplier;
    }
    /// <summary>
    /// Sets or replaces the speed multiplier supplied by this source.
    /// </summary>
    /// <param name="source">The gameplay tag identifying the speed multiplier to remove.</param>
    public void RemoveMovementMultiplier(GameplayTag source)
    {
        if (_speedMultipliers.TryGetValue(source, out _))
        {
            _speedMultipliers.Remove(source);
        }
    }

    
    public Vector3 velocity => Motor.Velocity;
    
    public void AddState(GameplayTag tag)
    {
        if (tag  == null) return;
        _gameplayTags.Add(tag);
    }

    public void RemoveState(GameplayTag tag)
    {
        if (tag == null) return;
        _gameplayTags.Remove(tag);
    }

    public bool HasState(GameplayTag tag)
    {
        if (tag == null) return false;
        return _gameplayTags.Contains(tag);
    }
}
