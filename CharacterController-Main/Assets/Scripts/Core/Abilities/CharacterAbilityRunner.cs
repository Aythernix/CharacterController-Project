using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAbilityRunner : CharacterModule
{
    [SerializeField] private List<CharacterAbility> _abilities = new();

    private CharacterContext _characterContext;

    private enum TickPhase { Early, Update, Late, Fixed }

    public override void Initialize(CharacterContext context)
    {
        _characterContext = context;

        _abilities.RemoveAll(ability => ability == null);
        _abilities.Sort((abilityA, abilityB) => abilityA.Priority.CompareTo(abilityB.Priority));

        for (int i = 0; i < _abilities.Count; i++)
        {
            _abilities[i].Initialize(context);
        }
    }
    public override void EarlyTick(float deltaTime)
    {
        RunActiveAbilities(TickPhase.Early, deltaTime);
    }

    public override void Tick(float deltaTime)
    {
        RunActiveAbilities(TickPhase.Update, deltaTime);
    }

    public override void LateTick(float deltaTime)
    {
        RunActiveAbilities(TickPhase.Late, deltaTime);
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        UpdateAbilityStates();
        RunActiveAbilities(TickPhase.Fixed, fixedDeltaTime);

    }

    private void UpdateAbilityStates()
    {
        bool isBlocked = false;

        for (int i = 0; i < _abilities.Count; i++)
        {
            var ability = _abilities[i];
            if (!ability.CanTick || !ability.isActiveAndEnabled) continue;

            if (isBlocked)
            {
                if (ability.IsActive) ability.CancelAbility();
                continue;
            }

            ability.EvaluateState(_characterContext.Input);

            if (ability.IsActive && ability.BlocksLowerPriority)
            {
                isBlocked = true;
            }
        }
    }


    private void RunActiveAbilities(TickPhase phase, float deltaTime)
    {
        for (int i = 0; i < _abilities.Count; i++)
        {
            var ability = _abilities[i];
            if (!ability.CanTick || !ability.isActiveAndEnabled || !ability.IsActive) continue;

            switch (phase)
            {
                case TickPhase.Early:
                    ability.EarlyTick(deltaTime);
                    break;
                case TickPhase.Update:
                    ability.Tick(deltaTime);
                    break;
                case TickPhase.Late:
                    ability.LateTick(deltaTime);
                    break;
                case TickPhase.Fixed:
                    ability.FixedTick(deltaTime);
                    break;
            }

            if (ability.BlocksLowerPriority) return;
        }
    }





}
