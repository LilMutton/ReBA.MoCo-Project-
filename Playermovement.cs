using UnityEngine;
using UnityEngine.EventSystems; // Required to detect UI interaction

// By: Mykaela Anne
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 100f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;
    public Transform playerCamera;

    private CharacterController controller;
    private float xRotation = 0f;

    private Vector3 velocity;  // Used for vertical velocity/gravity

    void Start()
    {
        controller = GetComponent<CharacterController>();
        LockCursor();  // Start with locked cursor
    }

    void Update()
    {
        // --- AUTO UNLOCK CURSOR OVER UI ---
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            UnlockCursor();
            return; // Skip movement & rotation while over UI
        }

        HandleCursorToggle();

        // Only move & rotate player if cursor is locked
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            MovePlayer();
            RotateCamera();
            ApplyGravityAndJump();
        }

        // Debug: check if grounded
        // Debug.Log("Is Grounded: " + controller.isGrounded);
    }

    void MovePlayer()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);
    }

    void RotateCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void ApplyGravityAndJump()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Small negative value to keep grounded
        }

        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            // v = sqrt(2 * jumpHeight * -gravity)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    void HandleCursorToggle()
    {
        // Press Escape to unlock cursor and enable UI interaction
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
        }

        // Left-click to lock cursor again (only if currently unlocked)
        if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.None)
        {
            LockCursor();
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}

