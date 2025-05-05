using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProxyController : MonoBehaviour
{
    private Rigidbody rigidBody;
    private Vector3 direction;
    private GravityBody gravityBody;

    // Start is called before the first frame update
    void Start()
    {
        //rigidBody = GetComponent<Rigidbody>();
        
    }
     void Update()
    {
        //direction = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")).normalized;
        //bool isGrounded = Physics.CheckSphere(groundCheck.position, GROUND_CHECK_RADIUS, groundMask);
    }
    void FixedUpdate()
    {
        
        // Vector3 localDirection = transform.forward * direction.z;
        // rigidBody.MovePosition(rigidBody.position + localDirection * (speed * Time.fixedDeltaTime));
        
        // Quaternion rightDirection = Quaternion.Euler(0f, direction.x * (TURN_SPEED * Time.fixedDeltaTime), 0f);
        // Quaternion newRotation = Quaternion.Slerp(rigidBody.rotation, rigidBody.rotation * rightDirection, Time.fixedDeltaTime * 3f);;
        // rigidBody.MoveRotation(newRotation);

    }
}
