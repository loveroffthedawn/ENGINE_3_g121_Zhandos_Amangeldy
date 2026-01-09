using System;
using UnityEngine;

public class ImmortalLiveComponent : ILiveComponent
{
    private Character selfCharacter;

    public bool IsAlive => true;
    public int MaxHealth => 1;
    public float Health => 1f;

#pragma warning disable 0067
    public event Action<Character> OnCharacterDeath;
#pragma warning restore 0067

    public void Initialize(Character selfCharacter)
    {
        //throw new NotImplementedException();
    }

    public void GetDamage(float damage)
    {
        Debug.Log("I am Immortal!");
    }
}
