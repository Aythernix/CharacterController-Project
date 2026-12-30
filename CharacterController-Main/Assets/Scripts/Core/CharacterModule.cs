using UnityEngine;

public abstract class CharacterModule : MonoBehaviour
{
    public abstract void Initialize();
    public virtual void Tick(float deltaTime) { }
    public virtual void FixedTick(float fixedDeltaTime) { }
    public virtual void EarlyTick(float deltaTime) { }
    public virtual void LateTick(float deltaTime) { }
}
