using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Variables
    [SerializeField] Rigidbody rb;
    [SerializeField] float moveSpeed;
    [SerializeField] PlayerInputActions playerControls;


    private InputAction moveAction;
    private Vector3 moveDirection;

    private InputAction jumpAction;
    [SerializeField] float jumpForce;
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

    // Update is called once per frame
    void Update()
    {
        // Get move input value
        moveDirection = moveAction.ReadValue<Vector3>();
        moveDirection.Normalize();
        
        // Jump
      
        if (jumpAction.WasPressedThisFrame() && canJump)
        {
            Jump();
            canJump = false;
        }
 
        
    }

    private void FixedUpdate()
    {
        rb.transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
    }

    private void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Ground")
        {
            Debug.Log(canJump);
            canJump = true;
        }
    }
}
