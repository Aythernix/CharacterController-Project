using System;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(ICharacterBrain))]
[RequireComponent (typeof(ICharacterMotor))]
public class CharacterContext : MonoBehaviour
{
    // --------- Refrences --------------------------------------------
    public ICharacterBrain Brain {  get; private set; }
    public ICharacterMotor Motor { get; private set; }

    private void Awake()
    {
        Brain = GetComponent<ICharacterBrain>();
        Motor = GetComponent<ICharacterMotor>();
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

        _events.TryGetValue(tag, out Action existing);
        _events[tag] = existing + listener;
    }

    public void Unsubscribe(GameplayTag tag, Action listener)
    {
        if (tag == null || listener == null) return;

        if (_events.TryGetValue(tag, out Action existing))
        {
            existing -= listener;

            if (existing == null)
            {
                _events.Remove(tag);
            }
            else
            {
                _events[tag] = existing;
            }
        }
    }

    // --------- States --------------------------------------------
    private readonly HashSet<GameplayTag> _gameplayTags = new();
    // Source, Mult
    private readonly Dictionary<GameplayTag, float> _speedMultipliers = new();

    
    public bool IsGrounded { get; private set; }
    public Vector3 GroundNormal { get; private set; }
    public float SpeedMultiplier
    {
        get
        {
            float total = 0;
            foreach (var mult in _speedMultipliers)
            {
                total += mult.Value;
            }
            if (total > 0) return total;
            else return 1;
        }
    }
    /// <summary>Returns the combined speed multiplier, or 1.0 when no modifiers are active.</summary>
    /// <param name="source">The source of the multiplier.</param>
    /// <param name="multiplier">
    /// The multiplier. <note type="note">Values below one are slower</note>
    /// </param>
    public void AddMultiplier (GameplayTag source , float multiplier)
    {
        _speedMultipliers[source] = multiplier;
    }
    /// <summary>
    /// Sets or replaces the speed multiplier supplied by this source.
    /// </summary>
    /// <param name="source">The gameplay tag identifying the speed multiplier to remove.</param>
    public void RemoveMultiplier(GameplayTag source)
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
        if (tag == null) return false
        return _gameplayTags.Contains(tag);
    }
}
