using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float acceleration = 120;
    [SerializeField] private float maxSpeed = 6;
    [SerializeField] private float friction = 24;
	[SerializeField] private float rotationSpeed;
	[SerializeField] private float minSlopeSine = .5f;
	InputAction moveAction;
    Rigidbody2D rb;

    bool onGroundCached;
    bool onGroundChecked;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
    }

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
        onGroundChecked = false;

        Rotate();
        Vector2 dir = moveAction.ReadValue<Vector2>();

        Vector2 gravityDir = Physics2D.gravity.normalized;

        Vector2 moveVec = Vector2.zero;

        if (gravityDir.x != 0 && gravityDir.y != 0)
        {
            moveVec = dir.x * -Mathf.Sign(gravityDir.y) * GavityManager.GravityRight;
        }
        else
        {
            moveVec = dir.x * Mathf.Sign(gravityDir.x) * Mathf.Sign(gravityDir.y) * -1 * GavityManager.GravityRight;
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

		if (movementVector != Vector2.zero && OnGroundCached())
        {
			float direction = Mathf.Sign(Vector2.Dot(movementVector, GavityManager.GravityRight));
			movementVector -= direction*friction*Time.deltaTime*GavityManager.GravityRight;
			if (Mathf.Sign(Vector2.Dot(movementVector, GavityManager.GravityRight)) != direction)
            {
				movementVector = Vector2.zero;
			}
		}

		// print($"{grav} | {GravityDir}");

		// moveVec += grav;

		rb.linearVelocity = movementVector + grav;
    }

    List<ContactPoint2D> contacts = new();

    bool OnGroundCached()
    {
        if (onGroundChecked)
        {
            return onGroundCached;
        }
        else
		{
            onGroundCached = OnGround();
			onGroundChecked = true;
			return onGroundCached;
        }
    }

    public bool OnGround()
    {
		rb.GetContacts(contacts);
		foreach (ContactPoint2D contact in contacts)
		{
			if (-Vector2.Dot(contact.normal, GavityManager.GravityDir) >= minSlopeSine)
			{
				return true;
			}
		}
        return false;
	}
}
