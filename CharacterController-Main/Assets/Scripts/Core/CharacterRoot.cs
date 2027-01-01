using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterContext))]
public class CharacterRoot : MonoBehaviour
{
    private CharacterContext _context;
    [SerializeField] private List<CharacterModule> _characterModuels;

    private void Awake()
    {
        _context = GetComponent<CharacterContext>();
        _characterModuels.RemoveAll(module => module == null);
        _characterModuels.Sort((moduleA, moduleB) => moduleA.Priority.CompareTo(moduleB.Priority));
        
        Initalizer();
    }

    void Initalizer()
    {
        for(int i = 0; i <  _characterModuels.Count; i++)
        {
            _characterModuels[i].Initialize(_context);
        }
    }

    private void Update()
    {
        EarlyTicker(Time.deltaTime);
        Ticker(Time.deltaTime);
    }

    private void LateUpdate()
    {
        LateTicker(Time.deltaTime);
        _context.Input?.ClearOneShotFrame();
    }

    private void FixedUpdate()
    {
        FixedTicker(Time.deltaTime);
        _context.Input?.ClearOneShotFixed();
    }

    void EarlyTicker(float earlyDeltaTime)
    {
        for (int i = 0; i < _characterModuels.Count; i++)
        {
            var module = _characterModuels[i];
            if (module.CanTick && module.isActiveAndEnabled) module.EarlyTick(earlyDeltaTime);
        }
    }

    void Ticker(float deltaTime)
    {
        for (int i = 0; i < _characterModuels.Count; i++)
        {
            var module = _characterModuels[i];
            if (module.CanTick && module.isActiveAndEnabled) module.Tick(deltaTime);
        }
    }
    void LateTicker(float lateDeltaTime)
    {
        for (int i = 0; i < _characterModuels.Count; i++)
        {
            var module = _characterModuels[i];
            if (module.CanTick && module.isActiveAndEnabled) module.LateTick(lateDeltaTime);
        }
    }

    void FixedTicker(float fixedDeltaTime)
    {
        for (int i = 0; i < _characterModuels.Count; i++)
        {
            var module = _characterModuels[i];
            if (module.CanTick && module.isActiveAndEnabled) module.FixedTick(fixedDeltaTime);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Auto-Collect Modules")]
    private void CollectModules()
    {
        _characterModuels.Clear();
        GetComponentsInChildren(true, _characterModuels);
        _characterModuels.Sort((moduleA, MoudleB) => moduleA.Priority.CompareTo(MoudleB.Priority));
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}