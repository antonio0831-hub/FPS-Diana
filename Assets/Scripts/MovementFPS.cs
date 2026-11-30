using UnityEngine;
using UnityEngine.InputSystem;
public class MovementFPS : MonoBehaviour
{
    [SerializeField] private InputActionReference move, look, jump, run;
    [SerializeField] private Transform camera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float walkSpeed, runSpeed, jumpForce, mouseSensitivity, cameraIncline;

    [SerializeField] private Transform cameraOrientation;
    private Rigidbody rb;
    private bool isRunning, isJumping;
    private Vector2 mouseDirection;
    private Transform orientation;

    private void Awake()
    {
       rb = GetComponent<Rigidbody>();
    }
    private void OnEnable()
    {
        move.action.Enable();
        look.action.Enable();
        jump.action.Enable();
        run.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;//bloquea el cursor en el centro
    }
    private void OnDisable()
    {
        move.action.Disable();
        look.action.Disable();
        jump.action.Disable();
        run.action.Disable();
    }
    void Start()
    {

    }

    void Update()
    {
        mouseDirection = move.action.ReadValue<Vector2>();
        isRunning = run.action.IsPressed();
        if (jump.action.WasPressedThisFrame())
        {
            isJumping = true;
        }
        Vector2 mouseInput = look.action.ReadValue<Vector2>();
        cameraOrientation.Rotate(0f, mouseInput.x * mouseSensitivity, 0f);//movimiento camara horizontal
        cameraIncline -= mouseInput.y * mouseSensitivity;
        cameraIncline = Mathf.Clamp(cameraIncline, -80f, 80f);
        camera.localRotation = Quaternion.Euler(cameraIncline, 0f, 0f);
    }

    private void FixedUpdate()
    {
        Vector3 direction = cameraOrientation.right * mouseDirection.x
            + cameraOrientation.forward * mouseDirection.y;
        direction = Vector3.ClampMagnitude(direction, 1f);

        float movementSpeed = isRunning ? runSpeed : walkSpeed;
        Vector3 speedTarget = direction * movementSpeed;
        rb.AddForce(speedTarget, ForceMode.VelocityChange);

        if(isJumping)
        {
            rb.AddForce(Vector3.up * jumpForce , ForceMode.VelocityChange);
        }
        isJumping = false;
    }
    
    private bool IsGrounded()
    {
        Vector3 groundCheck = rb.position + Vector3.down * 0.95f;

        return rb.linearVelocity.y <= 0.1f && Physics.CheckSphere(groundCheck, 0.12f, groundLayer);
    }


}
