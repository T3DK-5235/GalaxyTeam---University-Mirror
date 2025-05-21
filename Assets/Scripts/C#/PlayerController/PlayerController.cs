
using System.Collections;
using System.Collections.Generic;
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
    public Vector3 moveDirection;
    [SerializeField] private float turnSmoothTime;
    [SerializeField] private float turnSpeed;

    // --== Jump Variables ==--
    private InputAction jumpAction;
    [SerializeField] float jumpForce;
    [SerializeField] int numOfJumps;
    private bool isJumping;
    [SerializeField] private AudioSource jumpSound;

    // --== Pickup Variables ==--
    private InputAction pickupAction;
    private InputAction dropoffAction;

    [SerializeField] private int maxAttachedObjects = 2;
    [SerializeField] private Transform groundCheck;
    private const float PICKUP_RADIUS = 2f;
    private List<GameObject> attachedObjects;

    private void Awake()
    {
        playerControls = new PlayerInputActions();
        gravityBody = transform.GetComponent<GravityBody>();
        numOfJumps = 2;
        isJumping = false;
        playerAnimtor = GetComponent<Animator>();

        attachedObjects = new List<GameObject>();

    }

    private void OnEnable()
    {
        moveAction = playerControls.Player.Move;
        moveAction.Enable();

        jumpAction = playerControls.Player.Jump;
        jumpAction.Enable();

        pickupAction = playerControls.Player.PickUp;
        pickupAction.Enable();
        dropoffAction = playerControls.Player.PutDown;
        dropoffAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        pickupAction.Disable();
        dropoffAction.Disable();
    }

    void Update()
    {
        // Jump
        if (jumpAction.WasPressedThisFrame() && numOfJumps > 0)
        {
            playerAnimtor.SetBool("Jump", false);
            playerAnimtor.SetBool("IsGrounded", false);
            Jump();
        }

        if (playerAnimtor.GetBool("IsGrounded") == true)
        {
            playerAnimtor.SetFloat("YVelocity", 0);
        }
        else
        {
            playerAnimtor.SetFloat("YVelocity", rb.velocity.y);
        }
       
        if (pickupAction.WasPressedThisFrame()) 
        {
            playerAnimtor.SetTrigger("Interact");
            Pickup(); 
        }
        if (dropoffAction.WasPressedThisFrame()) { Dropoff(); }
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Jump()
    {
        
        isJumping = true;
        numOfJumps--;
        rb.velocity = new Vector3(-gravityBody.GravityDirection.x, 0, -gravityBody.GravityDirection.z);
        rb.AddForce(-gravityBody.GravityDirection * jumpForce, ForceMode.Impulse);
        playerAnimtor.SetBool("Jump", true);
        jumpSound.Play();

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

    private void Move()
    {
        // Get move input value into move direction
        moveDirection = moveAction.ReadValue<Vector3>();
        moveDirection.Normalize();
        Vector3 direction = new Vector3(moveDirection.x, 0.0f, moveDirection.z).normalized;

        // Update Z vel player anim bool
        playerAnimtor.SetFloat("ZVelocity", moveDirection.z);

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
            numOfJumps = 2;
            playerAnimtor.SetBool("IsGrounded", true);
            playerAnimtor.SetBool("Jump", false);
            isJumping = false;
            playerAnimtor.SetFloat("YVelocity", 0);
        }
    }

    private void Pickup()
    {
        //Debug.Log("Checking for Proxies");
        // Check for objects (or rather, their colliders) around the player
        Collider[] hitColliders = Physics.OverlapSphere(groundCheck.position, PICKUP_RADIUS);
        foreach (Collider hitCollider in hitColliders)
        {
            // If the current number of attached objects is the max, exit the for each loop as the player cannot pick up more objects
            if (attachedObjects.Count == maxAttachedObjects) { return; }

            // If any of those colliders are a player Proxy 
            if (hitCollider.tag == "PlayerProxy")
            {
                Debug.Log("Found Proxies");

                // Add the gameobject to the list of attached objects
                attachedObjects.Add(hitCollider.gameObject);

                // GameObject objectToFollow;
                // if(attachedObjects.Count == 1) { objectToFollow = this.gameObject; }
                // else { objectToFollow = attachedObjects[attachedObjects.Count - 1]; }

                //hitCollider.gameObject.GetComponent<ProxyController>().FollowPlayer(objectToFollow);

                // The list will be used like a stack (FIFO) so the position of any new object will be the same as the total number of objects
                // Even though lists start at 0, this value won't need adjustment due it being used in the position of the attached object to the player,
                // Where multiplying by index 0 for the first object wouldn't help
                int listIndex = attachedObjects.Count;
                hitCollider.gameObject.GetComponent<ProxyController>().FollowPlayer(this.gameObject, listIndex);
            }

        }
    }

    private void Dropoff()
    {
        if (attachedObjects.Count != 0)
        {
            //attachedObjects[attachedObjects.Count - 1].GetComponent<ProxyController>().DetatchFromPlayer();
            //attachedObjects.RemoveAt(attachedObjects.Count - 1);
        }
    }

    public void DestroyListItem(GameObject listItem)
    {
        for (int i = 0; i < attachedObjects.Count; i++)
        {
            if (attachedObjects[i] == listItem)
            {
                attachedObjects.Remove(listItem);
                Destroy(listItem);
            }
        }
    }

    public bool HasChargedBattery()
    {
        foreach (GameObject obj in attachedObjects)
        {
            if (obj.name == "battery charged(Clone)")
            {
                return true;
            }
        }
    return false;
}
}



