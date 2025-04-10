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
    [SerializeField] private float maxLookUp;
    [SerializeField] private float maxLookDown;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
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
        rotateCamera();

        transform.position = player.transform.position;
    }

    // Camera Rotation based on Follow Target object
    private void rotateCamera()
    {
        rotateDirection = rotateAction.ReadValue<Vector2>();
        transform.rotation *= Quaternion.AngleAxis(rotateDirection.x * cameraRotationSpeed * Time.deltaTime, Vector3.up);
        transform.rotation *= Quaternion.AngleAxis(-rotateDirection.y * cameraRotationSpeed * Time.deltaTime, Vector3.right);

        var angles = transform.localEulerAngles;
        angles.z = 0;

        var angle = transform.localEulerAngles.x;

        // Clamp the Up/Down rotation
        if (angle > 180 && angle < maxLookUp)
        {
            angles.x = maxLookUp;
        }
        else if (angle < 180 && angle > maxLookDown)
        {
            angles.x = maxLookDown;
        }

        transform.localEulerAngles = angles;
    }
}
