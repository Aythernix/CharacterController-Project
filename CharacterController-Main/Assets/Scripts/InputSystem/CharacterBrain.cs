using UnityEngine;

public abstract class CharacterBrain : CharacterModule
{
    public abstract CharacterInputData CurrentInput { get; protected set; }
}
