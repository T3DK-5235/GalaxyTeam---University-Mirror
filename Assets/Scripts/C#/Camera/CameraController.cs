using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    // --== Variables ==--
    [SerializeField] PlayerInputActions inputActions;
    [SerializeField] GameObject player;
    [SerializeField] private float cameraRotationSpeed;
    private InputAction rotateAction;
    private Vector2 rotateDirection;
    [SerializeField] private Vector3 offset;
    [SerializeField] private Transform cameraTransform;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        cameraTransform.position = transform.position + offset;
        transform.rotation = Quaternion.Euler(Vector3.zero);
    }

    private void OnEnable()
    {
        rotateAction = inputActions.Camera.Rotate;
        rotateAction.Enable();
    }

    private void OnDisable()
    {
        rotateAction.Disable();
    }

    private void Update()
    {
        // Camera Rotation based on Follow Target object
        rotateDirection = rotateAction.ReadValue<Vector2>();
        if (rotateDirection != Vector2.zero)
        {
            rotateCamera();
        }

        Cursor.lockState = CursorLockMode.Locked;
        transform.position = player.transform.position;
    }

    // Camera Rotation based on Follow Target object
    private void rotateCamera()
    {
        transform.rotation *= Quaternion.AngleAxis(rotateDirection.x * cameraRotationSpeed * Time.deltaTime, Vector3.up);
        transform.rotation *= Quaternion.AngleAxis(-rotateDirection.y * cameraRotationSpeed * Time.deltaTime, Vector3.right);
    }

    public Vector2 getRotateDirection() { return rotateDirection; }
}
