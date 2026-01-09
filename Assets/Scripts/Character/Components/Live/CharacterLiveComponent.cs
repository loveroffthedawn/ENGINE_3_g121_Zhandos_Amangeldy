using System;
using UnityEngine;

public class CharacterLiveComponent : ILiveComponent
{
    private Character selfCharacter;
    private float health;
    private float maxHealth = 5;
    private float damageMultiplier = 1f;

    public event Action<Character> OnCharacterDeath;

    public bool IsAlive => health > 0;
    public int MaxHealth => (int)maxHealth;
    public float Health => health;

    public void Initialize(Character selfCharacter)
    {
        this.selfCharacter = selfCharacter;
        health = maxHealth;
    }

    public void GetDamage(float damage)
    {
        if (!IsAlive) return;

        health -= damage * damageMultiplier;

        Debug.Log($"{selfCharacter.name} took {damage} damage. Health left: {health}");


        if (health <= 0)
        {
            health = 0;
            OnCharacterDeath?.Invoke(selfCharacter);
            Debug.Log($"{selfCharacter.name} is dead");
        }
    }
}
