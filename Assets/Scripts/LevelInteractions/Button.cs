using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Button : Signal
{
    [SerializeField] private float maxDistance;

    [SerializeField] private float speed;
    [SerializeField] private float activationThreshold;
    [SerializeField] private int pressMommentum;
    private Vector3 startPos;
    private float curentDistance = 0;
    private bool sent = false;
    private int framePressCount;

    private Rigidbody2D rb;
    private Collider2D collider2D;

    void Start()
    {
        collider2D = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
    }

    void FixedUpdate()
    {
        UpdateMove();
        CheckIfShouldSend();
        if (framePressCount > 0)
        {
            framePressCount--;
        }
    }

    void CheckIfShouldSend()
    {
        if (curentDistance > activationThreshold && !sent)
        {
            sent = true;
            SendSignals(true);
        }
        else if (curentDistance < activationThreshold && sent)
        {
            sent = false;
            SendSignals(false);
        }
    }

    void UpdateMove()
    {
        if (framePressCount > 0)
        {
            curentDistance = Mathf.MoveTowards(curentDistance, maxDistance, speed * Time.deltaTime);
        }
        else
        {
            curentDistance = Mathf.MoveTowards(curentDistance, 0, speed * Time.deltaTime);
        }
        ChangePostion(startPos - transform.up * curentDistance);
    }

    [SerializeField] ContactFilter2D contactFilter2D;

    void ChangePostion(Vector3 newPos)
    {
        Vector3 difVec = newPos - transform.position;
        rb.MovePosition(newPos);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionStay2D(Collision2D collision)
    {
        List<ContactPoint2D> contacts = new();
        collision.GetContacts(contacts);
        foreach (var item in contacts)
        {
            if (Vector2.Dot(-item.normal.normalized, transform.up.normalized) > 0.6f)
            {
                framePressCount = pressMommentum;
            }
        }
    }
}
