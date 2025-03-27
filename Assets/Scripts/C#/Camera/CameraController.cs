using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    // --== Variables ==--
    [SerializeField] private float turnSpeed;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float yOffset;
    [SerializeField] private float zOffset;
    [SerializeField] PlayerInputActions inputActions;
    [SerializeField] GameObject player;

    private InputAction rotate;
    private Vector3 rotateCamera;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        offset = new Vector3(player.transform.position.x, player.transform.position.y + yOffset, player.transform.position.z + zOffset);
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnEnable()
    {
        rotate = inputActions.Camera.Rotate;
        rotate.Enable();
    }

    private void OnDisable()
    {
        rotate.Disable();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rotateCamera = rotate.ReadValue<Vector2>();
        offset = Quaternion.AngleAxis(rotateCamera.x * turnSpeed * Time.deltaTime, Vector3.up) * offset;
        transform.position = player.transform.position + offset;
        transform.LookAt(player.transform.position);
    }
}
