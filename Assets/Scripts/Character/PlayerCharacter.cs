using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : Character
{
    public override Character CharacterTarget
    {
        get
        {
            Character target = null;
            float minDistance = float.MaxValue;
            List<Character> list = GameManager.Instance.CharacterFactory.ActiveCharacters;

            foreach (var c in list)
            {
                if (c.CharacterType == CharacterType.Player) continue;
                float dist = Vector3.Distance(transform.position, c.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    target = c;
                }
            }
            return target;
        }
    }

    public override void Initialize()
    {
        base.Initialize();

        var live = new ImmortalLiveComponent();
        live.Initialize(this);
        LiveComponent = live;

        InputComponent = new PlayerInputComponent();
        AttackComponent = new CharacterAttackComponent();
        AttackComponent.Initialize(this);
    }

    public override void Update()
    {
        if (!LiveComponent.IsAlive) return;

        Vector3 moveDir = InputComponent.GetMoveDirection();

        if (CharacterTarget == null)
            MovableComponent.Rotation(moveDir);
        else
        {
            MovableComponent.Rotation(moveDir);
            if (Input.GetButtonDown("Jump"))
                AttackComponent?.MakeDamage(CharacterTarget);
        }

        MovableComponent.Move(moveDir);
        MovableComponent.Rotation(moveDir);
    }
}
