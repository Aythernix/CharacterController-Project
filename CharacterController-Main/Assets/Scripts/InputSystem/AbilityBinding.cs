using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public struct AbilityBinding
{
    
    [SerializeField] private GameplayTag _tag;
    [SerializeField] private InputActionReference _inputAction;

    private CharacterInputData _targetInput;

    public void Bind(CharacterInputData targetInput)
    {
        if (_tag == null || _inputAction == null) return;

        _targetInput = targetInput;
        _inputAction.action.performed += OnPerformed;
        _inputAction.action.canceled += OnCanceled;
    }
    public void Unbind(CharacterInputData targetInput)
    {
        if (_tag == null || _inputAction == null) return;

        _inputAction.action.performed -= OnPerformed;
        _inputAction.action.canceled -= OnCanceled;
        _targetInput = null;
    }

    private void OnPerformed(InputAction.CallbackContext _) => _targetInput?.SetHeld(_tag, true);
    private void OnCanceled(InputAction.CallbackContext _) => _targetInput?.SetHeld(_tag, false);
}
