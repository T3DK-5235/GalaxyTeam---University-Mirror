using UnityEngine;

public class SimpleCameraFreeFlight : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;

    [Header("Look")]
    [SerializeField] private float mouseSensitivity = 100f;
    private float yaw = 0f;
    private float pitch = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // --- MOUSE LOOK ---
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yaw += mx;
        pitch -= my;
        pitch = Mathf.Clamp(pitch, -90f, 90f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // --- MOVEMENT ---
        Vector3 dir = Vector3.zero;
        dir += transform.forward * Input.GetAxis("Vertical"); 
        dir += transform.right * Input.GetAxis("Horizontal"); 

        transform.position += dir * moveSpeed * Time.deltaTime;
    }
}