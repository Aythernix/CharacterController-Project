using System.Collections.Generic;
using UnityEngine;

public sealed class CharacterInputData
{
    public Vector2 Move { get; private set; }
    public Vector2 Look { get; private set; }

    private readonly HashSet<GameplayTag> _held = new();
    private readonly HashSet<GameplayTag> _pressedFrame = new();
    private readonly HashSet<GameplayTag> _pressedFixed = new();
    private readonly HashSet<GameplayTag> _releasedFrame = new();
    private readonly HashSet<GameplayTag> _releasedFixed = new();

    public void SetMove(Vector2 value) =>Move = Vector2.ClampMagnitude(value, 1f);

    public void SetLook(Vector2 value) => Look = value;

    /// <summary>
    /// Sets an input as held.
    /// Can be used a press to trigger a release
    /// </summary>
    /// <param name="action">The action.</param>
    /// <param name="isHeld">if set to <c>true</c> [is held].</param>
    public void SetHeld(GameplayTag action, bool isHeld)
    {
        if (action == null) return;

        if (isHeld && _held.Add(action))
        {
            _pressedFrame.Add(action);
            _pressedFixed.Add(action);
        }
        else if (!isHeld && _held.Remove(action))
        {
            _releasedFrame.Add(action);
            _releasedFixed.Add(action);
        }
    }

    /// <summary>
    /// Triggers the specified action.
    /// Does not record a release
    /// </summary>
    /// <param name="action">The action.</param>
    public void Trigger(GameplayTag action)
    {
        if (action == null) return;

        _pressedFrame.Add(action);
        _pressedFixed.Add(action);
    }

    public bool IsHeld(GameplayTag action) => _held.Contains(action);
    public bool WasPressedFrame(GameplayTag action) => _pressedFrame.Contains(action);
    public bool WasPressedFixed(GameplayTag action) => _pressedFixed.Contains(action);
    public bool WasReleasedFrame(GameplayTag action) => _releasedFrame.Contains(action);
    public bool WasReleasedFixed(GameplayTag action) => _releasedFixed.Contains(action);

    public void ClearOneShotFrame()
    {
        _pressedFrame.Clear();
        _releasedFrame.Clear();
    }

    public void ClearOneShotFixed()
    {
        _pressedFixed.Clear();
        _releasedFixed.Clear();
    }

    public void ClearAll()
    {
        Move = Vector2.zero;
        Look = Vector2.zero;
        _held.Clear();
        ClearOneShotFrame();
        ClearOneShotFixed();
    }
}