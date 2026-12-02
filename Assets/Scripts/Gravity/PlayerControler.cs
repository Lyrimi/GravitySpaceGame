using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

public class PlayerControler : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float maxSpeed = 3;
    InputAction moveAction;
    Rigidbody2D rb;

    Vector2 GraivtyRight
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

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        Vector2 dir = moveAction.ReadValue<Vector2>();

        Vector2 GravityDir = Physics2D.gravity.normalized;

        Vector2 moveVec = Vector2.zero;

        if (GravityDir.x != 0 && GravityDir.y != 0)
        {
            moveVec = dir.x * GraivtyRight * speed * -Mathf.Sign(GravityDir.y);
        }
        else
        {
            moveVec = dir.x * GraivtyRight * speed * Mathf.Sign(GravityDir.x) * Mathf.Sign(GravityDir.y) * -1;
        }

        rb.AddForce(moveVec);

        Vector2 grav = Vector2.Dot(rb.linearVelocity, GravityDir) * GravityDir;

        Vector2 movementVector = rb.linearVelocity - grav;

        movementVector = Vector2.ClampMagnitude(movementVector, maxSpeed);


        // print($"{grav} | {GravityDir}");

        // moveVec += grav;

        rb.linearVelocity = movementVector + grav;
    }
}
