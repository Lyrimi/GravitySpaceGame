using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GavityManager : MonoBehaviour
{

    InputAction JumpAction;

    [SerializeField] private float GravityStrength;

    [SerializeField] private GravityChanger gravityChanger;
    [SerializeField] private GravityDisabler gravityDisabler;

    [SerializeField] private bool togleButton;
    private bool isEnabled = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        JumpAction = InputSystem.actions.FindAction("Jump");

        JumpAction.performed += OnJumpStart;
        JumpAction.canceled += OnJumpStop;

        gravityChanger.gameObject.SetActive(false);

    }

    void OnDestroy()
    {
        JumpAction.performed -= OnJumpStart;
        JumpAction.canceled -= OnJumpStop;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnJumpStart(InputAction.CallbackContext callbackContext)
    {
        if (togleButton)
        {
            if (isEnabled)
            {
                isEnabled = !isEnabled;
                StopChangeGravity();
            }
            else
            {
                isEnabled = !isEnabled;
                StartChangeGravity();
            }
            return;
        }

        StartChangeGravity();
    }

    void OnJumpStop(InputAction.CallbackContext callbackContext)
    {
        if (togleButton)
        {
            return;
        }
        StopChangeGravity();
    }

    void StartChangeGravity()
    {
        gravityChanger.gameObject.SetActive(true);
        gravityDisabler.DisableGravity();
    }

    void StopChangeGravity()
    {
        gravityDisabler.EnableGravity();
        Vector2 dir = gravityChanger.CurrentDirection.Direction;
        Physics2D.gravity = dir * GravityStrength;
        gravityChanger.gameObject.SetActive(false);
    }
}
