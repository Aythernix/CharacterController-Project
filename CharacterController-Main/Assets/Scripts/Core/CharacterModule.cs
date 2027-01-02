using UnityEngine;

public abstract class CharacterModule : MonoBehaviour
{
    [SerializeField] private int _priority = 0;
    [SerializeField] private bool _canTick = true;

    public virtual int Priority 
    {  
        get { return _priority; } 
    }
    public bool CanTick
    {
        get { return _canTick; }
        set { _canTick = value; }
    }

    public abstract void Initialize(CharacterContext context);
    public virtual void Tick(float deltaTime) { }
    public virtual void FixedTick(float fixedDeltaTime) { }
    public virtual void EarlyTick(float deltaTime) { }
    public virtual void LateTick(float deltaTime) { }
}
