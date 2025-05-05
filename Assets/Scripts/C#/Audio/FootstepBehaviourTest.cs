using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Georgia test script for footstep audio behaviour on different floor materials
public class FootstepBehaviourTest : MonoBehaviour
{
    [SerializeField] private float speed = 6.0f;
    [SerializeField] private float footstepInterval = 0.5f;
    [SerializeField] private LayerMask groundLayer;

    // Audio sources
    [SerializeField] private AudioSource footstepAudioSource;
    [SerializeField] private AudioClip grassClip;
    [SerializeField] private AudioClip dirtClip;
    [SerializeField] private AudioClip stoneClip;
    [SerializeField] private AudioClip woodClip;

    private Rigidbody rb;
    private float footstepTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
 
    private void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal") * speed;
        float moveZ = Input.GetAxis("Vertical") * speed;

        Vector3 moveThisFrame = new Vector3(moveX, 0.0f, moveZ);
        moveThisFrame = transform.TransformDirection(moveThisFrame);

        Vector3 newVelocity = new Vector3(moveThisFrame.x, rb.velocity.y, moveThisFrame.z); // Keep gravity
        rb.velocity = newVelocity;

        FootStepPlayer(moveX, moveZ);
    }

     private void FootStepPlayer(float moveX, float moveZ)
    {
        footstepTimer += Time.deltaTime;
        
        if ((Mathf.Abs(moveX) > 0.1f || Mathf.Abs(moveZ) > 0.1f) && footstepTimer > footstepInterval)
    {
        PlayFootstepSound();
        footstepTimer = 0f;
    }
    else if (Mathf.Abs(moveX) <= 0.1f && Mathf.Abs(moveZ) <= 0.1f) // Player stopped moving
    {
        if (footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Stop();  // Stop the footstep sound when not moving
        }
    }
}

    private void PlayFootstepSound()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 2f, groundLayer))
        {
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("GroundSurface"))
            {
                switch (hit.collider.tag)
                {
                    case "GrassGround":
                        footstepAudioSource.clip = grassClip;
                        break;
                    case "DirtGround":
                        footstepAudioSource.clip = dirtClip;
                        break;
                    case "StoneGround":
                        footstepAudioSource.clip = stoneClip;
                        break;
                    case "WoodGround":
                        footstepAudioSource.clip = woodClip;
                        break;
                    default:
                        return; 
                }
            
                if (!footstepAudioSource.isPlaying)
                {
                    footstepAudioSource.Play();
                }
            }
        }
    }
}

