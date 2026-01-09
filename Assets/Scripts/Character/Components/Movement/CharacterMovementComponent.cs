using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovementComponent : IMovable
{
    private CharacterData characterData;
    private float speed;

    public float Speed
    {
        get => speed;
        set
        {
            if (value < 0) return;
            speed = value;
        }
    }

    public void Initialize(Character character)
    {
        characterData = character.CharacterData;
        speed = characterData.DefaultSpeed;
    }

    public void Move(Vector3 direction)
    {
        if (direction == Vector3.zero)
        {
            characterData.CharacterController.Move(Vector3.zero);
            return;
        }

        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        Vector3 move = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
        characterData.CharacterController.Move(move * speed * Time.deltaTime);
    }

    public void Rotation(Vector3 direction)
    {
        if (direction == Vector3.zero) return;

        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        Vector3 euler = characterData.CharacterTransform.eulerAngles;
        characterData.CharacterTransform.rotation =
            Quaternion.Euler(0, Mathf.LerpAngle(euler.y, targetAngle, 0.1f), 0);
    }
}
