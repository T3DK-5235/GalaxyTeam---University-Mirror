using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TempPlayerController : MonoBehaviour
{
    [SerializeField] private Transform camera;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float speed = 5;
    [SerializeField] private float jumpForce = 500f;
    [SerializeField] private int maxAttachedObjects = 3;

    private const float GROUND_CHECK_RADIUS = 0.3f;
    private const float TURN_SPEED = 1500f;
    
    private const float PICKUP_RADIUS = 2f;
    private Rigidbody rigidBody;
    private Vector3 direction;
    private GravityBody gravityBody;

    private List<GameObject> attachedObjects;

    // Start is called before the first frame update
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        gravityBody = transform.GetComponent<GravityBody>();

        attachedObjects = new List<GameObject>{};
    }

    // Update is called once per frame
    void Update()
    {
        // Every frame get the direction the player is moving in
        direction = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")).normalized;
        bool isGrounded = Physics.CheckSphere(groundCheck.position, GROUND_CHECK_RADIUS, groundMask);

        //TODO handle logic for on moving platform?

        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            //-gravityBody.GravityDirection * jumpForce 
           //Vector3 temp = new Vector3(0,10,0);
           rigidBody.AddForce(-gravityBody.GravityDirection * jumpForce, ForceMode.Impulse);
        }
        
        //TODO migrate this to main player controller
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Checking for Proxies");
            // Check for objects (or rather, their colliders) around the player
            Collider[] hitColliders = Physics.OverlapSphere(groundCheck.position, PICKUP_RADIUS);
            foreach (Collider hitCollider in hitColliders)
            {
                // If the current number of attached objects is the max, exit the for each loop as the player cannot pick up more objects
                if (attachedObjects.Count == maxAttachedObjects) { return; }

                // If any of those colliders are a player Proxy 
                if(hitCollider.tag == "PlayerProxy")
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

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (attachedObjects.Count != 0)
            {
                attachedObjects[attachedObjects.Count - 1].GetComponent<ProxyController>().DetatchFromPlayer();
                attachedObjects.RemoveAt(attachedObjects.Count - 1);
            }
        }
    }

    void FixedUpdate()
    {
        bool isRunning = direction.magnitude > 0.1f;
        
        if (isRunning)
        {
            Vector3 localDirection = transform.forward * direction.z;
            rigidBody.MovePosition(rigidBody.position + localDirection * (speed * Time.fixedDeltaTime));
            
            Quaternion rightDirection = Quaternion.Euler(0f, direction.x * (TURN_SPEED * Time.fixedDeltaTime), 0f);
            Quaternion newRotation = Quaternion.Slerp(rigidBody.rotation, rigidBody.rotation * rightDirection, Time.fixedDeltaTime * 3f);;
            rigidBody.MoveRotation(newRotation);
        }


    }
}
