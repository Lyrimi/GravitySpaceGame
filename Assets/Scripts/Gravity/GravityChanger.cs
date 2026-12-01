using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GravityChanger : MonoBehaviour
{
    [SerializeField] GravityDirection[] Directions;

    [SerializeField] GameObject StartArrow;

    [SerializeField] float Deadzone = 0.7f;

    GravityDirection currentDirection;
    public GravityDirection CurrentDirection
    {
        get
        {
            return currentDirection;
        }
        set
        {
            if (currentDirection != null)
            {
                currentDirection.SetInactive();
            }
            currentDirection = value;
            value.SetActive();
        }
    }

    InputAction moveAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var item in Directions)
        {
            if (item.Arrow == StartArrow)
            {
                CurrentDirection = item;
                break;
            }
        }
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.performed += OnMove;
    }

    void OnDestroy()
    {
        moveAction.performed -= OnMove;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnMove(InputAction.CallbackContext callbackContext)
    {
        if (!gameObject.activeSelf)
        {
            return;
        }
        Vector2 vec = callbackContext.ReadValue<Vector2>();
        if (vec.magnitude > Deadzone)
        {
            UpdateCurrentDir(vec);
        }
    }

    void UpdateCurrentDir(Vector2 Pos)
    {
        GravityDirection Dir = null;

        float ClosestDisatance = 1000;

        foreach (var item in Directions)
        {
            if (!item.Arrow.gameObject.activeSelf)
            {
                continue;
            }
            float dist = (item.Direction - Pos).magnitude;

            if (dist == ClosestDisatance)
            {
                Dir = null;
                continue;
            }
            if (dist < ClosestDisatance)
            {
                ClosestDisatance = dist;
                Dir = item;
            }
        }

        if (Dir == null)
        {
            return;
        }

        CurrentDirection = Dir;
    }

}

[Serializable]
public class GravityDirection
{
    public GameObject Arrow;
    public Vector2 Direction;

    Color baseColor = Color.white;
    Color activeColor = Color.red;

    public void SetActive()
    {
        SpriteRenderer rend = Arrow.GetComponent<SpriteRenderer>();
        rend.color = activeColor;
    }

    public void SetInactive()
    {
        SpriteRenderer rend = Arrow.GetComponent<SpriteRenderer>();
        rend.color = baseColor;
    }
}
