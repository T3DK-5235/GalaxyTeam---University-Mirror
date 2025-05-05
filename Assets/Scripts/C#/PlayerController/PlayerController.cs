using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class PlayerController : MonoBehaviour
{
    // --==Variables==--
    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInputActions playerControls;
    private GravityBody gravityBody;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Rigidbody rigidBody;

    // --== Move Variables ==--
    private InputAction moveAction;
    [SerializeField] private float moveSpeed;
    private Vector3 moveDirection;
    [SerializeField] private float turnSmoothTime;
    [SerializeField] private float turnSpeed;

    // --== Jump Variables ==--
    private InputAction jumpAction;
    [SerializeField] float jumpForce;
    [SerializeField] int numOfJumps;

    private void Awake()
    {
        playerControls = new PlayerInputActions();
        gravityBody = transform.GetComponent<GravityBody>();
        numOfJumps = 2;

        // Lock Cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        moveAction = playerControls.Player.Move;
        moveAction.Enable();

        jumpAction = playerControls.Player.Jump;
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }

    void Update()
    {
        // Jump
        if (jumpAction.WasPressedThisFrame() && numOfJumps > 0)
        {
            Jump();
            numOfJumps--;
        }
    }

    private void FixedUpdate()
    {
        move();
    }

    private void Jump()
    {
        rb.velocity = new Vector3(-gravityBody.GravityDirection.x, 0, -gravityBody.GravityDirection.z);
        rb.AddForce(-gravityBody.GravityDirection * jumpForce, ForceMode.Impulse);
    }

    private void move()
    {
        // Get move input value into move direction
        moveDirection = moveAction.ReadValue<Vector3>();
        moveDirection.Normalize();
        Vector3 direction = new Vector3(moveDirection.x, 0.0f, moveDirection.z).normalized;

        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);

    }

    private void OnCollisionEnter(Collision collision)
    {  
        if (collision.gameObject.layer == 6)
        {
            numOfJumps = 2;
        }
    }
}



