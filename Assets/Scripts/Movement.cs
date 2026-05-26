using UnityEngine;

public class Movement : MonoBehaviour
{
    public float moveSpeed = 5f;

    protected Rigidbody rb;
    protected Vector3 currentMoveDirection;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public void SetMoveDirection(Vector2 direction)
    {
        currentMoveDirection = new Vector3(direction.x, 0f, direction.y);
    }
    public void FixedUpdate()
    {
        Vector3 targetVelocity = currentMoveDirection * moveSpeed;
        targetVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = targetVelocity; 
    }
}
