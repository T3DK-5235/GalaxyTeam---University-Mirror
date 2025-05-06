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
    [SerializeField] private Vector3 offset;
    [SerializeField] private Transform cameraTransform;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        cameraTransform.position = transform.position + offset;
        cameraTransform.rotation = player.transform.rotation;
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
        //cameraTransform.transform.rotation = Quaternion.Euler(cameraTransform.rotation.x, cameraTransform.rotation.y, player.transform.rotation.z);
   
    }

    // Camera Rotation based on Follow Target object
    private void rotateCamera()
    {
        rotateDirection = rotateAction.ReadValue<Vector2>();
        transform.rotation *= Quaternion.AngleAxis(rotateDirection.x * cameraRotationSpeed * Time.deltaTime, Vector3.up);
        transform.rotation *= Quaternion.AngleAxis(-rotateDirection.y * cameraRotationSpeed * Time.deltaTime, Vector3.right);
    }
}
