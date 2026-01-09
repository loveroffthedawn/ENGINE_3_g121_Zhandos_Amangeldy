using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAttackComponent : IAttackComponent
{
    private Transform characterTransform;
    public float Damage => 5f;

    public void Initialize(Character character)
    {
        characterTransform = character.CharacterData.CharacterTransform;
    }

    public void MakeDamage(Character target)
    {
        if (target == null || !target.LiveComponent.IsAlive) return;

        if (Vector3.Distance(target.transform.position, characterTransform.position) > 3f) return;

        target.LiveComponent.GetDamage(Damage);
        Debug.Log($"{characterTransform.name} made {Damage} damage {target.name}");
    }
}
