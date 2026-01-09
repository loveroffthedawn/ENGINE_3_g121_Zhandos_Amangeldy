using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IAttackComponent
{
    public float Damage { get; }

    public void Initialize(Character character);

    public void MakeDamage(Character target);
}