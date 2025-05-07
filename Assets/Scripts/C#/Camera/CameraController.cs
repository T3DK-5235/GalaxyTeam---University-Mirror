using System.Collections;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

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
    public Vector3 screenPosition;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        cameraTransform.position = transform.position + offset;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        StartCoroutine(EnableControls());
    }

    private IEnumerator EnableControls()
    {
        yield return new WaitForSeconds(0.1f);
        rotateAction = inputActions.Camera.Rotate;
        rotateAction.Enable();
    }

    private void OnDisable()
    {
        rotateAction.Disable();
    }

    private void Update()
    {
        screenPosition = Input.mousePosition;

        // Camera Rotation based on Follow Target object
        rotateDirection = rotateAction.ReadValue<Vector2>();
        if (rotateDirection != Vector2.zero)
        {
            RotateCamera();
        }
        transform.position = player.transform.position;
    }

    // Camera Rotation based on Follow Target object
    private void RotateCamera()
    {
        transform.rotation *= Quaternion.AngleAxis(rotateDirection.x * cameraRotationSpeed * Time.deltaTime, Vector3.up);
        transform.rotation *= Quaternion.AngleAxis(-rotateDirection.y * cameraRotationSpeed * Time.deltaTime, Vector3.right);
    }

    public Vector2 GetRotateDirection() { return rotateDirection; }
}
