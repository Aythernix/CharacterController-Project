using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterContext : MonoBehaviour
{
    // --------- Refrences --------------------------------------------
    public ICharacterBrain Brain {  get; private set; }
    public ICharacterMotor Motor { get; private set; }

    // --------- Event Bus --------------------------------------------
    private readonly Dictionary<GameplayTag, Action> _events = new();

    public void RaiseEvent(GameplayTag tag)
    {
        if (tag == null)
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
            float total = 1;
            foreach (var mult in _speedMultipliers)
            {
                total += mult.Value;
            }
            return total;
        }
    }
    public void AddMultiplier (GameplayTag source , float multiplier)
    {
        _speedMultipliers.Add(source, multiplier);
    }
    public void RemoveMultiplier(GameplayTag source)
    {
        if (_speedMultipliers.ContainsKey(source))
        {
            _speedMultipliers.Remove(source);
        }
    }

    Vector3 velocity => Motor.Velocity;
    
    
    void AddState(GameplayTag tag)
    {
        _gameplayTags.Add(tag);
    }
    void RemoveState(GameplayTag tag)
    {
        _gameplayTags.Remove(tag);
    }
    bool HasState(GameplayTag tag)
    {
        return _gameplayTags.Contains(tag);
    }
}
