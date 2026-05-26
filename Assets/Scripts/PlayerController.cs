using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : Movement
{

    protected override void Awake()
    {
        base.Awake();
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        currentMoveDirection = new Vector3(input.x, 0f, input.y);
    }

}
