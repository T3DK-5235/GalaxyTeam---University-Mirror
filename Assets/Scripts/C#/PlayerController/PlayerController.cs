<<<<<<< Updated upstream
=======
using System.Collections;
using System.Collections.Generic;
>>>>>>> Stashed changes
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
    Animator playerAnimtor;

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
    private bool isJumping;

    private void Awake()
    {
        playerControls = new PlayerInputActions();
        gravityBody = transform.GetComponent<GravityBody>();
        numOfJumps = 2;
<<<<<<< Updated upstream

        // Lock Cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
=======
        isJumping = false;
        playerAnimtor = GetComponent<Animator>();
>>>>>>> Stashed changes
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
            playerAnimtor.SetBool("Jump", false);
            playerAnimtor.SetBool("IsGrounded", false);
            Jump();
        }
    }

    private void FixedUpdate()
    {
        move();
    }

    private void Jump()
    {
        
        isJumping = true;
        numOfJumps--;
        rb.velocity = new Vector3(-gravityBody.GravityDirection.x, 0, -gravityBody.GravityDirection.z);
        rb.AddForce(-gravityBody.GravityDirection * jumpForce, ForceMode.Impulse);
        playerAnimtor.SetBool("Jump", true);

        if (playerAnimtor.GetBool("Jump") && numOfJumps == 0)
        {
            StartCoroutine(DoubleJump());
        }
    }

    private IEnumerator DoubleJump()
    {
        playerAnimtor.SetBool("Jump", false);
        yield return new WaitForSeconds(0.1f);
        playerAnimtor.SetBool("Jump", true);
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

        if (moveDirection != Vector3.zero && !isJumping)
        {
            playerAnimtor.SetBool("Run", true);
        }
        else
        {
            playerAnimtor.SetBool("Run", false);
        }

    }

    private void OnCollisionEnter(Collision collision)
    {  
        if (collision.gameObject.layer == 6)
        {
            Debug.Log("Collide");
            numOfJumps = 2;
            playerAnimtor.SetBool("IsGrounded", true);
            playerAnimtor.SetBool("Jump", false);
            isJumping = false;
        }
    }
}



