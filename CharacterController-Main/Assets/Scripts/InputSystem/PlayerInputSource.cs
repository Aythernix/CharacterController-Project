
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputSource : CharacterModule
{
    [Header("Vector Input Actions")]
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _lookAction;

    [Header("Ability Tags")]
    [SerializeField] private List<AbilityBinding> _abilityBinds = new();

    private CharacterContext _context;
    private bool _subscribed;

    public override void Initialize(CharacterContext context)
    {
        _context = context;

        if (isActiveAndEnabled) SubscribeInput();
    }

    private void OnEnable()
    {
        SubscribeInput();
    }

    private void OnDisable()
    {
        UnsubscribeInput();
    }

    private void SubscribeInput()
    {
        // OnEnable may run before the root initializes this module.
        if (_context == null || _subscribed) return;

        BindVector(_moveAction, OnMove);
        BindVector(_lookAction, OnLook);

        foreach (var ability in _abilityBinds)
        {
            ability.Bind(_context.Input);
        }

        _subscribed = true;
    }

    private void UnsubscribeInput()
    {
        if (!_subscribed) return;

        UnbindVector(_moveAction, OnMove);
        UnbindVector(_lookAction, OnLook);

        foreach (var ability in _abilityBinds)
        {
            ability.Unbind(_context.Input);
        }

        _subscribed = false;
    }

    private void BindVector(InputActionReference actionRef, Action<InputAction.CallbackContext> method)
    {
        if (actionRef == null) return;
        actionRef.action.performed += method;
        actionRef.action.canceled += method;
        actionRef.action.Enable();
    }

    private void UnbindVector(InputActionReference actionRef, Action<InputAction.CallbackContext> method)
    {
        if (actionRef == null) return;
        actionRef.action.performed -= method;
        actionRef.action.canceled -= method;
        actionRef.action.Disable();
    }

    private void OnMove(InputAction.CallbackContext ctx) => _context.Input.SetMove(ctx.ReadValue<Vector2>());
    private void OnLook (InputAction.CallbackContext ctx) => _context.Input.SetLook(ctx.ReadValue<Vector2>());


}