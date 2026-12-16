using UnityEngine;
using UnityEngine.InputSystem;

public class GavityManager : MonoBehaviour
{
    public static Vector2 GravityRight { get; private set; }

    private InputAction jumpAction;

    [SerializeField] private PlayerControler playerControler;

    [SerializeField] private float gravityStrength;

    [SerializeField] private GravityChanger gravityChanger;
    [SerializeField] private GravityDisabler gravityDisabler;

    [SerializeField] private bool toggleButton;


    private bool isEnabled = false;

	void Awake()
    {
		Vector2 gravNormal = Physics2D.gravity.normalized;
		GravityRight = new(-gravNormal.y, gravNormal.x);
	}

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
		GravityRight = new(-dir.y, dir.x);

		gravityChanger.gameObject.SetActive(false);
    }
}
