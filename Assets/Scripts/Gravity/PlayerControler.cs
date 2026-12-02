using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float acceleration = 60;
    [SerializeField] private float maxSpeed = 3;
	[SerializeField] private float friction = 1;
	InputAction moveAction;
    Rigidbody2D rb;

    Vector2 GravityRight
    {
        get
        {
            Vector2 gravNormal = Physics2D.gravity.normalized;
            return new(-gravNormal.y, gravNormal.x);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Vector2 dir = moveAction.ReadValue<Vector2>();

        Vector2 gravityDir = Physics2D.gravity.normalized;

        Vector2 moveVec = Vector2.zero;

        if (gravityDir.x != 0 && gravityDir.y != 0)
        {
            moveVec = dir.x * -Mathf.Sign(gravityDir.y) * GravityRight;
        }
        else
        {
            moveVec = dir.x * Mathf.Sign(gravityDir.x) * Mathf.Sign(gravityDir.y) * -1 * GravityRight;
        }

        Vector2 grav = Vector2.Dot(rb.linearVelocity, gravityDir) * gravityDir;

        Vector2 movementVector = rb.linearVelocity - grav;

		if (moveVec != Vector2.zero)
        {
            float magnitude = movementVector.magnitude;
            float accel;
            if (magnitude > 0)
            {
                accel = Mathf.Lerp(acceleration, 0, magnitude*Mathf.Sign(Vector2.Dot(moveVec, movementVector))/maxSpeed);
			}
            else
            {
                accel = acceleration;
            }

            moveVec *= accel*Time.deltaTime;

            movementVector += moveVec;
		}

        if (movementVector != Vector2.zero && true)
		{
            float direction = Mathf.Sign(Vector2.Dot(movementVector, GravityRight));
            movementVector -= direction*friction*Time.deltaTime*GravityRight;
            if (Mathf.Sign(Vector2.Dot(movementVector, GravityRight)) != direction)
            {
                movementVector = Vector2.zero;
            }
		}

        rb.linearVelocity = grav + movementVector;
    }
}
