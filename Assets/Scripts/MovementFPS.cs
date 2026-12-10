using UnityEngine;
using UnityEngine.InputSystem;


public class MovementFPS : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference move, look, jump, run;

    [Header("Cámara")]
    [SerializeField] private Transform cameraOrientation; // gira en horizontal (izquierda/derecha)
    [SerializeField] private Transform playerCamera;      // hija de cameraOrientation, gira en vertical (arriba/abajo)
    [SerializeField] private float mouseSensitivity = 0.1f;

    [Header("Movimiento")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpCooldown = 0.2f; // evita saltos dobles justo después de despegar

    [Header("Suelo")]
    [SerializeField] private LayerMask groundLayer;           // capas que cuentan como suelo (NUNCA la capa Player)
    [SerializeField] private float groundCheckRadius = 0.3f;  // un poco menor que el radio de la cápsula

    private Rigidbody rb;
    private Collider bodyCollider;
    private Vector2 moveInput;
    private bool isRunning, jumpRequested;
    private float cameraIncline;
    private float nextJumpTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bodyCollider = GetComponent<Collider>();
        rb.freezeRotation = true; // que la cápsula no se caiga al chocar
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void OnEnable()
    {
        move.action.Enable();
        look.action.Enable();
        jump.action.Enable();
        run.action.Enable();
        Cursor.lockState = CursorLockMode.Locked; // bloquea el cursor en el centro
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        move.action.Disable();
        look.action.Disable();
        jump.action.Disable();
        run.action.Disable();
    }

    private void Update()
    {
        moveInput = move.action.ReadValue<Vector2>();
        isRunning = run.action.IsPressed();
        if (jump.action.WasPressedThisFrame())
        {
            jumpRequested = true;
        }

        // Cámara
        Vector2 mouseInput = look.action.ReadValue<Vector2>();
        cameraOrientation.Rotate(0f, mouseInput.x * mouseSensitivity, 0f); // horizontal
        cameraIncline -= mouseInput.y * mouseSensitivity;                    // vertical
        cameraIncline = Mathf.Clamp(cameraIncline, -80f, 80f);
        playerCamera.localRotation = Quaternion.Euler(cameraIncline, 0f, 0f);
    }

    private void FixedUpdate()
    {
        Vector3 direction = cameraOrientation.right * moveInput.x
                          + cameraOrientation.forward * moveInput.y;
        direction.y = 0f;
        direction = Vector3.ClampMagnitude(direction, 1f);

        float movementSpeed = isRunning ? runSpeed : walkSpeed;
        Vector3 targetVelocity = direction * movementSpeed;

        // Asignamos la velocidad horizontal y conservamos la vertical (gravedad / salto)
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);

        if (jumpRequested && Time.time >= nextJumpTime && IsGrounded())
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            nextJumpTime = Time.time + jumpCooldown;
        }
        jumpRequested = false;
    }

    // Punto de comprobación: en los pies de la cápsula, calculado a partir de su tamaño real
    private Vector3 GroundCheckPoint()
    {
        Collider col = bodyCollider != null ? bodyCollider : GetComponent<Collider>();
        Bounds b = col.bounds;
        return new Vector3(b.center.x, b.min.y + groundCheckRadius - 0.1f, b.center.z);
    }

    private bool IsGrounded()
    {
        return Physics.CheckSphere(GroundCheckPoint(), groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);
    }

    // Dibuja la esfera de detección de suelo en la escena (solo con el objeto seleccionado)
    private void OnDrawGizmosSelected()
    {
        if (GetComponent<Collider>() == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(GroundCheckPoint(), groundCheckRadius);
    }
}