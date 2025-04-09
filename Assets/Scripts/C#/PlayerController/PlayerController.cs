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
    

    // --== Move Variables ==--
    private InputAction moveAction;
    [SerializeField] private float moveSpeed;
    private Vector3 moveDirection;

    // --== Jump Variables ==--
    private InputAction jumpAction;
    [SerializeField] float jumpForce;
    [SerializeField] int numOfJumps;

    // --== Camera Rotation Variables ==--
    [SerializeField] private float rotationSpeed;
    [SerializeField] private GameObject followTransform;
    private InputAction rotateAction;
    private Vector2 rotateDirection;
    private Quaternion nextRotation;
    [SerializeField] private float rotationLerp;

    // Required functions for new input system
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

        rotateAction = playerControls.Camera.Rotate;
        rotateAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        rotateAction.Disable();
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

        // Camera Rotation based on Follow Target object
        rotateCamera();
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
   
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);

        // Rotate Player
        followTransform.transform.rotation 
    }

    // Camera Rotation based on Follow Target object
    private void rotateCamera()
    {
        //rotateDirection = rotateAction.ReadValue<Vector2>();
        //followTransform.transform.rotation *= Quaternion.AngleAxis(rotateDirection.x * rotationSpeed * Time.deltaTime, Vector3.up);
        //followTransform.transform.rotation *= Quaternion.AngleAxis(-rotateDirection.y * rotationSpeed * Time.deltaTime, Vector3.right);
        //var angles = followTransform.transform.localEulerAngles;
        //angles.z = 0;

        //var angle = followTransform.transform.localEulerAngles.x;

        //// Clamp the Up/Down rotation
        //if (angle > 180 && angle < 340)
        //{
        //    angles.x = 340;
        //}
        //else if (angle < 180 && angle > 40)
        //{
        //    angles.x = 40;
        //}

        //followTransform.transform.localEulerAngles = angles;

        //nextRotation = Quaternion.Lerp(followTransform.transform.rotation, nextRotation, Time.deltaTime * rotationLerp);

        //// Set the player rotation based on the look transform
        ////transform.rotation = Quaternion.Euler(0, followTransform.transform.rotation.eulerAngles.y, 0);
        //// Reset the y rotation of the look transform
        ////followTransform.transform.localEulerAngles = new Vector3(angles.x, 0, 0);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("collided planet");
        Debug.Log(collision.gameObject.layer.ToString() + "..." + groundMask.value.ToString());
            //groundMask.value
        if (collision.gameObject.layer == 6)
        {
            Debug.Log("Collide");
            numOfJumps = 2;
        }
    }
}
