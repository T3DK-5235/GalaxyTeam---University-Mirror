using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // --==Variables==--
    [SerializeField] Rigidbody rb;
    [SerializeField] PlayerInputActions playerControls;

    // --== Move Variables ==--
    private InputAction moveAction;
    [SerializeField] float moveSpeed;
    private Vector3 moveDirection;

    // --== Jump Variables ==--
    private InputAction jumpAction;
    [SerializeField] float jumpForce;
    [SerializeField] int numOfJumps = 2;
    private bool canJump = true;

    // Required functions for new input system
   private void Awake()
    {
        playerControls = new PlayerInputActions();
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

    // Called when script is loaded
    private void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Get move input value into move direction
        moveDirection = moveAction.ReadValue<Vector3>();
        moveDirection.Normalize();
        
        // Jump
        if (jumpAction.WasPressedThisFrame() && canJump)
        {
            Jump();
            numOfJumps--;
            if (numOfJumps == 0)
            {
                canJump = false;
            }
        }
 
        
    }

    private void FixedUpdate()
    {
        rb.transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
    }


    private void Jump()
    {
        rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
        rb.AddForce(Vector3.up * jumpForce);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Ground")
        {
            canJump = true;
            numOfJumps = 2;
        }
    }
}
