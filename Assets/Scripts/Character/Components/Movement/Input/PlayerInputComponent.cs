using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInputComponent : IInputComponent
{
    public Vector3 GetMoveDirection()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        return new Vector3(h, 0, v).normalized;
    }
}
