using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform playerTransform; // Reference to the player
    public Vector3 offset; // Offset for the camera position
    public float mouseSensitivity = 100f;
    public float rotationSmoothTime = 0.1f; // Smoothness for rotation

    private Vector3 currentRotation;
    private Vector3 rotationSmoothVelocity;
    private float yaw; // Horizontal rotation
    private float pitch; // Vertical rotation

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Lock the cursor
    }

    void LateUpdate()
    {
        RotateCamera();
        FollowPlayer();
    }

    void RotateCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -40f, 85f); // Limit vertical rotation to avoid flipping

        Vector3 targetRotation = new Vector3(pitch, yaw);
        currentRotation = Vector3.SmoothDamp(currentRotation, targetRotation, ref rotationSmoothVelocity, rotationSmoothTime);

        transform.eulerAngles = currentRotation;
    }

    void FollowPlayer()
    {
        Vector3 targetPosition = playerTransform.position + Quaternion.Euler(0, yaw, 0) * offset;
        transform.position = targetPosition;
    }
}