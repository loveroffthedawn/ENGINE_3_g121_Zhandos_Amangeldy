using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCharacter : Character
{
    [SerializeField] private AIState aiState;
    [SerializeField] private float AttackRange = 3f;

    public override Character CharacterTarget =>
        GameManager.Instance.CharacterFactory.Player;

    public override void Initialize()
    {
        base.Initialize();

        var live = new CharacterLiveComponent();
        live.Initialize(this);
        LiveComponent = live;

        AttackComponent = new CharacterAttackComponent();
        AttackComponent.Initialize(this);

        InputComponent = new AIInputComponent(CharacterTarget, characterData.CharacterTransform);
    }

    public override void Update()
    {
        if (CharacterTarget == null || !LiveComponent.IsAlive) return;

        float distance = Vector3.Distance(transform.position, CharacterTarget.transform.position);
        aiState = distance <= AttackRange ? AIState.Attack : AIState.MoveToTarget;

        switch (aiState)
        {
            case AIState.MoveToTarget: Move(); AttackComponent.MakeDamage(CharacterTarget); break;
            case AIState.Attack: Attack(); break;
        }
    }

    private void Move()
    {
        if (CharacterTarget == null) return;

        Vector3 moveDir = InputComponent.GetMoveDirection();
        MovableComponent.Move(moveDir);
        MovableComponent.Rotation(moveDir);
    }

    private void Attack()
    {
        if (CharacterTarget == null) return;

        Vector3 dir = InputComponent.GetMoveDirection();
        MovableComponent.Move(Vector3.zero);
        MovableComponent.Rotation(dir);
        AttackComponent.MakeDamage(CharacterTarget);
    }
}
