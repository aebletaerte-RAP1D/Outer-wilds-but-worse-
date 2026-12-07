using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]

public class SC_RigidbodyWalker : MonoBehaviour
{
    [Header("Walking")]
    public float speed = 15f;
    public bool canJump = true;
    public float jumpHeight = 2f;

    [Header("Flight")]
    public float flightSpeed = 15f;
    public float flightBoost = 2f;
    public float maxVelocityChange = 10f;

    [Header("Camera")]
    public Camera playerCamera;
    public float lookSpeed = 2f;
    public float lookXLimit = 60f;

    private bool grounded = false;
    private bool jumpRequested = false;

    private Rigidbody r;
    private SC_PlayerFlight playerFlight;

    public float groundCheckDistance = 1.2f;
    public LayerMask groundLayers = ~0;

    private float cameraPitch = 0f;

    void Awake()
    {
        r = GetComponent<Rigidbody>();
        playerFlight = GetComponent<SC_PlayerFlight>();

        r.freezeRotation = true;
        r.useGravity = false;
        r.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Keyboard.current == null || Mouse.current == null)
            return;

        // Mouse look
        float mouseY = Mouse.current.delta.y.ReadValue();
        float mouseX = Mouse.current.delta.x.ReadValue();

        cameraPitch -= mouseY * lookSpeed * Time.deltaTime;
        cameraPitch = Mathf.Clamp(
            cameraPitch,
            -lookXLimit,
            lookXLimit
        );

        if (playerCamera != null)
        {
            playerCamera.transform.localRotation =
                Quaternion.Euler(cameraPitch, 0f, 0f);
        }

        transform.Rotate(
            0f,
            mouseX * lookSpeed * Time.deltaTime,
            0f
        );

        // Jump input for normal movement
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (playerFlight == null || !playerFlight.isFlying)
                jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        CheckGround();
        if (Keyboard.current == null)
            return;

        // FLIGHT MODE
        if (playerFlight != null && playerFlight.isFlying)
        {
            MoveWhileFlying();
            grounded = false;
            jumpRequested = false;
            return;
        }

        // NORMAL WALKING MODE
        if (grounded)
        {
            Vector3 forwardDir = Vector3.Cross(
                transform.up,
                -playerCamera.transform.right
            ).normalized;

            Vector3 rightDir = Vector3.Cross(
                transform.up,
                playerCamera.transform.forward
            ).normalized;

            float vertical = 0f;
            float horizontal = 0f;

            if (Keyboard.current.wKey.isPressed)
                vertical += 1f;

            if (Keyboard.current.sKey.isPressed)
                vertical -= 1f;

            if (Keyboard.current.dKey.isPressed)
                horizontal += 1f;

            if (Keyboard.current.aKey.isPressed)
                horizontal -= 1f;

            Vector3 targetVelocity =
                (forwardDir * vertical + rightDir * horizontal) * speed;

            Vector3 velocity =
                transform.InverseTransformDirection(r.linearVelocity);

            velocity.y = 0f;

            velocity = transform.TransformDirection(velocity);

            Vector3 velocityChange =
                transform.InverseTransformDirection(
                    targetVelocity - velocity
                );

            velocityChange.x = Mathf.Clamp(
                velocityChange.x,
                -maxVelocityChange,
                maxVelocityChange
            );

            velocityChange.z = Mathf.Clamp(
                velocityChange.z,
                -maxVelocityChange,
                maxVelocityChange
            );

            velocityChange.y = 0f;

            velocityChange =
                transform.TransformDirection(velocityChange);

            r.AddForce(velocityChange, ForceMode.VelocityChange);

            if (jumpRequested && canJump)
            {
                r.AddForce(
                    transform.up * jumpHeight,
                    ForceMode.VelocityChange
                );
            }
        }
        Debug.Log("Grounded: " + grounded);
        jumpRequested = false;
        grounded = false;
    }

    void MoveWhileFlying()
    {
        Vector3 moveDirection = Vector3.zero;

        // Camera-relative movement
        if (Keyboard.current.wKey.isPressed)
            moveDirection += playerCamera.transform.forward;

        if (Keyboard.current.sKey.isPressed)
            moveDirection -= playerCamera.transform.forward;

        if (Keyboard.current.dKey.isPressed)
            moveDirection += playerCamera.transform.right;

        if (Keyboard.current.aKey.isPressed)
            moveDirection -= playerCamera.transform.right;

        // Vertical movement
        if (Keyboard.current.spaceKey.isPressed)
            moveDirection += transform.up;

        if (Keyboard.current.leftCtrlKey.isPressed)
            moveDirection -= transform.up;

        // Flight speed
        float currentSpeed = flightSpeed;

        if (Keyboard.current.leftShiftKey.isPressed)
            currentSpeed *= flightBoost;

        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        Vector3 targetVelocity = moveDirection * currentSpeed;

        // Adjust Rigidbody velocity
        Vector3 velocityChange = targetVelocity - r.linearVelocity;

        velocityChange = Vector3.ClampMagnitude(
            velocityChange,
            maxVelocityChange
        );

        r.AddForce(
            velocityChange,
            ForceMode.VelocityChange
        );
    }

void CheckGround()
{
    grounded = false;

    if (playerCamera == null)
        return;

    Vector3 gravityUp = transform.up;

    // Check towards the planet surface
    Vector3 checkDirection = -gravityUp;

    if (Physics.Raycast(
        transform.position,
        checkDirection,
        out RaycastHit hit,
        groundCheckDistance,
        groundLayers))
    {
        grounded = true;
    }
    Debug.Log("Grounded: " + grounded);
}
}