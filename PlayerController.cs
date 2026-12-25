using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float WalkSpeed = 5f; // walk speed
    [SerializeField] private float Jump = 8f; // jump
    [SerializeField] private float Gravity = 20f; // gravity

    private Camera mainCamera;
    private CharacterController characterController;

    private InputAction moveInput;
    private InputAction jumpInput;

    private AudioSource source;

    private float currentMovement = 0f;
    private Vector3 moveDirection = Vector3.zero;
    private bool jumped = false;

    void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();

        moveInput = InputSystem.actions.FindAction("Move");
        jumpInput = InputSystem.actions.FindAction("Jump");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentMovement = WalkSpeed;

        jumpInput.started += Jumped;

        source = GetComponent<AudioSource>();
    }

    void Update()
    {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        if (!characterController.isGrounded)
        {
            jumped = false;
        }

        HandleMovement(moveVector);
    }

    private void HandleMovement(Vector2 moveVector)
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;

        Vector2 newSpeed = new Vector2(moveVector.y * currentMovement, moveVector.x * currentMovement);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
        moveDirection.y = (jumped && characterController.isGrounded) ? Jump : oldY;

        if (!characterController.isGrounded)
            moveDirection.y -= Gravity * Time.deltaTime;


        characterController.Move(moveDirection * Time.deltaTime);
    }

    private void Jumped(InputAction.CallbackContext callbackContext)
    {
        jumped = true;
    }


}
