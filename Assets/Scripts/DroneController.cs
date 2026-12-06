using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float verticalSpeed = 6f;
    [SerializeField] private float acceleration = 8f;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float minPitch = -40f;   // look up limit
    [SerializeField] private float maxPitch = 40f;    // look down limit

    private Rigidbody rb;
    private Vector3 targetVelocity;
    private float yaw;
    private float pitch;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    private void Start()
    {
        yaw = transform.eulerAngles.y;
        LockCursor(true);
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        // Escape frees the cursor, left click captures it again
        if (kb.escapeKey.wasPressedThisFrame) LockCursor(false);
        if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked) LockCursor(true);

        // Mouse look (only while the cursor is locked)
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 delta = mouse.delta.ReadValue();
            yaw += delta.x * mouseSensitivity;
            pitch -= delta.y * mouseSensitivity;   // mouse up = look up
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        // W/S = forward/back, A/D = strafe left/right
        float forward = 0f;
        float strafe = 0f;
        if (kb.wKey.isPressed) forward += 1f;
        if (kb.sKey.isPressed) forward -= 1f;
        if (kb.dKey.isPressed) strafe += 1f;
        if (kb.aKey.isPressed) strafe -= 1f;

        // Q = up, E = down
        float vertical = 0f;
        if (kb.qKey.isPressed) vertical += 1f;
        if (kb.eKey.isPressed) vertical -= 1f;

        // Movement uses yaw only, so W stays level even when looking up or down
        Quaternion yawRotation = Quaternion.Euler(0f, yaw, 0f);
        Vector3 horizontal = yawRotation * (Vector3.forward * forward + Vector3.right * strafe);
        if (horizontal.sqrMagnitude > 1f) horizontal.Normalize();

        targetVelocity = horizontal * moveSpeed + Vector3.up * vertical * verticalSpeed;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        rb.MoveRotation(Quaternion.Euler(pitch, yaw, 0f));
    }

    private void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}