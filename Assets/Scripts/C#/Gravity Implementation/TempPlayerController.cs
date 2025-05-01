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

    private const float GROUND_CHECK_RADIUS = 0.3f;
    private const float TURN_SPEED = 1500f;
    
    private Rigidbody rigidBody;
    private Vector3 direction;
    private GravityBody gravityBody;

    // Start is called before the first frame update
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        gravityBody = transform.GetComponent<GravityBody>();
    }

    // Update is called once per frame
    void Update()
    {
        // Every frame get the direction the player is moving in
        direction = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")).normalized;
        bool isGrounded = Physics.CheckSphere(groundCheck.position, GROUND_CHECK_RADIUS, groundMask);

        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            //-gravityBody.GravityDirection * jumpForce 
           //Vector3 temp = new Vector3(0,10,0);
           rigidBody.AddForce(-gravityBody.GravityDirection * jumpForce, ForceMode.Impulse);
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
