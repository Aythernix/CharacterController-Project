using UnityEngine;

public abstract class CharacterModule : MonoBehaviour
{
    public int priority;
    public abstract void Initialize(CharacterContext context);
    public virtual void Tick(float deltaTime) { }
    public virtual void FixedTick(float fixedDeltaTime) { }
    public virtual void EarlyTick(float deltaTime) { }
    public virtual void LateTick(float deltaTime) { }
}
