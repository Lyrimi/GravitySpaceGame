using UnityEngine;
using UnityEngine.InputSystem;

public class GavityManager : MonoBehaviour
{
    static Vector2 _gravityDir;
	public static Vector2 GravityDir 
        {
            get
            {
                return _gravityDir;
            }
            private set
            {
                _gravityDir = value;
                GravityRight = new(-value.y, value.x);
		    }
        }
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
		GravityDir = Physics2D.gravity.normalized;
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

        GravityDir = gravityChanger.CurrentDirection.Direction;
        Physics2D.gravity = GravityDir * gravityStrength;

		gravityChanger.gameObject.SetActive(false);
    }
}
