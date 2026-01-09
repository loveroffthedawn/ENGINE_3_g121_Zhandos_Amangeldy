using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIInputComponent : IInputComponent
{
    private Character target;
    private Transform selfTransform;

    public AIInputComponent(Character target, Transform selfTransform)
    {
        this.target = target;
        this.selfTransform = selfTransform;
    }

    public Vector3 GetMoveDirection()
    {
        if (target == null) return Vector3.zero;

        Vector3 dir = target.transform.position - selfTransform.position;
        dir.y = 0;
        return dir.normalized;
    }
}
