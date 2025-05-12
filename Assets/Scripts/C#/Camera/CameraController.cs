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
    private InputAction panLeftAction;
    private InputAction panRightAction;
    private float panLeftValue;
    private float panRightValue;
    [SerializeField] private float panSpeed;
    [SerializeField] private Vector3 offset;
    [SerializeField] private Transform cameraTransform;
    private bool isFollowingPlayer;
    [SerializeField] private bool playerLockedCamera;
    private bool cameraInputEnabled;


    private void Awake()
    {
        inputActions = new PlayerInputActions();
        cameraTransform.position = transform.position + offset;
        isFollowingPlayer = true;
        playerLockedCamera = true;
        cameraInputEnabled = false;
    }

    private void OnEnable()
    {
        StartCoroutine(EnableControls());
        panLeftAction = inputActions.Camera.PanLeft;
        panRightAction = inputActions.Camera.PanRight;

        panLeftAction.Enable();
        panRightAction.Enable();
    }

    private IEnumerator EnableControls()
    {
        yield return new WaitForSeconds(0.1f);
        rotateAction = inputActions.Camera.Rotate;
        rotateAction.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        cameraInputEnabled = true;
    }

    private void OnDisable()
    {
        rotateAction.Disable();
        panLeftAction.Disable();
        panRightAction.Disable();
    }

    private void Update()
    {
        // Camera Rotation based on Follow Target object
        if (cameraInputEnabled == true) { rotateDirection = rotateAction.ReadValue<Vector2>(); }
        panLeftValue = panLeftAction.ReadValue<float>();
        panRightValue = panRightAction.ReadValue<float>();
        RotateCamera();

        if (isFollowingPlayer)
        {
            transform.position = player.transform.position;
        }
    }

    // Camera Rotation based on Follow Target object
    private void RotateCamera()
    {
        if (playerLockedCamera)
        {
            // Uncomment the 2 lines below to return to old setup!
            transform.rotation *= Quaternion.AngleAxis(rotateDirection.x * cameraRotationSpeed * Time.deltaTime, Vector3.up);
            transform.rotation *= Quaternion.AngleAxis(-rotateDirection.y * cameraRotationSpeed * Time.deltaTime, Vector3.right);
            //transform.rotation *= Quaternion.AngleAxis(panLeftValue * panSpeed * Time.deltaTime, Vector3.forward);
            //transform.rotation *= Quaternion.AngleAxis(-panRightValue * panSpeed * Time.deltaTime, Vector3.forward);

            // ATTEMPT 1 AT CORRECT Z ROTATION
            //Vector3 playerRotation = new Vector3(0, 0, player.transform.rotation.z);

            //if (transform.rotation.z < player.transform.rotation.z)
            //{
            //    transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, 1);
            //}
            //else if (transform.rotation.z > player.transform.rotation.z)
            //{
            //    transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, -1);
            //}

            // ATTEMPT 2, somewhat free look around, auto follow on player forward with movement input
            if (player.GetComponent<PlayerController>().moveDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, player.transform.rotation, cameraRotationSpeed * Time.deltaTime);
            }
            else
            {
                //transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, player.transform.eulerAngles.z);
            }
        }
    }

    public Vector2 GetRotateDirection() { return rotateDirection; }

    public void AdjustOffset(int additionalOffset)
    {
        //TODO maybe change this to a lerp? (Don't use a while loop with the lerp, it bricks Unity 90% of the time)
        cameraTransform.Translate(new Vector3 (0, 0, additionalOffset));
    }

    public void TogglePlayerLockedCamera(bool playerLockedCamera)
    {
        if (playerLockedCamera) { playerLockedCamera = true; }
        else { playerLockedCamera = false; }
    }
}
