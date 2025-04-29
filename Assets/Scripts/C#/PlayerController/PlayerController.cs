using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // --==Variables==--
    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInputActions playerControls;
    private GravityBody gravityBody;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Rigidbody rigidBody;
    [SerializeField] private float GRAVITY_FORCE;
    [SerializeField] private Camera cameraTransform;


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

    // --== Rotation Variables ==--
    [SerializeField] GameObject followObject;

    // Required functions for new input system
    private void Awake()
    {
        playerControls = new PlayerInputActions();
        gravityBody = transform.GetComponent<GravityBody>();
        numOfJumps = 2;
        GRAVITY_FORCE = 800;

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

    // Update is called once per frame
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


        //Rotate Player
        //float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        //float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSpeed, turnSmoothTime);

        //transform.localRotation = Quaternion.Euler(-gravityBody.GravityDirection.x, angle, -gravityBody.GravityDirection.z);

        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);

    }


    private void OnCollisionEnter(Collision collision)
    {  
        if (collision.gameObject.layer == 6)
        {
            Debug.Log("Collide");
            numOfJumps = 2;
        }
    }
}
