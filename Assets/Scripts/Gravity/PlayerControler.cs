using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float acceleration = 120;
    [SerializeField] private float maxSpeed = 6;
    [SerializeField] private float friction = 24;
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

    [SerializeField] private float rotationSpeed;

    void Rotate()
    {
        Vector3 target = (Vector3)(Physics2D.gravity.normalized * -1);
        target.z = 0;

        float signedAngle = Vector2.SignedAngle(target, transform.up);

        float angleStep = Mathf.MoveTowardsAngle(0, signedAngle, rotationSpeed * Time.deltaTime);

        transform.Rotate(new(0, 0, -angleStep));

        //transform.up = Vector3.RotateTowards(transform.up, Target, rotationSpeed * Time.deltaTime * Mathf.Deg2Rad, 0);
    }

    void FixedUpdate()
    {
        Rotate();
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
                accel = Mathf.Lerp(acceleration, 0, magnitude * Mathf.Sign(Vector2.Dot(moveVec, movementVector)) / maxSpeed);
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

		// print($"{grav} | {GravityDir}");

		// moveVec += grav;

		rb.linearVelocity = movementVector + grav;
    }
}
