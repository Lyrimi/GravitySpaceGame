using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GavityManager : MonoBehaviour
{

    private InputAction jumpAction;

    [SerializeField] private PlayerControler playerControler;

    [SerializeField] private float gravityStrength;

    [SerializeField] private GravityChanger gravityChanger;
    [SerializeField] private GravityDisabler gravityDisabler;

    [SerializeField] private bool toggleButton;


    private bool isEnabled = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jumpAction = InputSystem.actions.FindAction("Jump");

        jumpAction.performed += OnJumpStart;
        jumpAction.canceled += OnJumpStop;

        gravityChanger.gameObject.SetActive(false);

    }

    void OnDestroy()
    {
        jumpAction.performed -= OnJumpStart;
        jumpAction.canceled -= OnJumpStop;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnJumpStart(InputAction.CallbackContext callbackContext)
    {
        if (toggleButton)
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
        if (toggleButton)
        {
            return;
        }
        StopChangeGravity();
    }

    void StartChangeGravity()
    {
        playerControler.enabled = false;
        Time.timeScale = 0.1f;
        gravityChanger.gameObject.SetActive(true);
        gravityDisabler.DisableGravity();
    }

    void StopChangeGravity()
    {
        Time.timeScale = 1f;
        playerControler.enabled = true;
        gravityDisabler.EnableGravity();
        Vector2 dir = gravityChanger.CurrentDirection.Direction;
        Physics2D.gravity = dir * gravityStrength;
        gravityChanger.gameObject.SetActive(false);

        playerControler.transform.up = dir * -1;
    }
}
