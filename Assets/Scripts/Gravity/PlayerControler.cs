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

        Vector2 moveVec = dir.x * transform.right * speed;

        Vector2 GravityDir = Physics2D.gravity.normalized;
        Vector2 grav = rb.linearVelocity * GravityDir * Mathf.Sign(GravityDir.x) * Mathf.Sign(GravityDir.y);

        print($"{grav} | {GravityDir}");

        moveVec += grav;

        rb.linearVelocity = moveVec;
    }
}
