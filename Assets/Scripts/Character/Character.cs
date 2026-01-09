using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Character : MonoBehaviour
{
    [SerializeField] private CharacterType characterType;
    [SerializeField] protected CharacterData characterData;

    public CharacterData CharacterData => characterData;
    public CharacterType CharacterType => characterType;

    public abstract Character CharacterTarget { get; }

    public IMovable MovableComponent { get; protected set; }
    public ILiveComponent LiveComponent { get; protected set; }
    public IAttackComponent AttackComponent { get; protected set; }
    public IInputComponent InputComponent { get; protected set; }

    public virtual void Initialize()
    {
        MovableComponent = new CharacterMovementComponent();
        MovableComponent.Initialize(this);
    }

    public abstract void Update();
}
