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
    [SerializeField] private AudioClip metalClip;

    private CharacterController playerController;
    private float footstepTimer;

    void Start()
    {
        playerController = GetComponent<CharacterController>();
    }
 
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal") * speed; 
        float moveZ = Input.GetAxis("Vertical") * speed;  

        FootStepPlayer(moveX, moveZ);

        Vector3 moveThisFrame = new Vector3(moveX, 0.0f, moveZ);
        moveThisFrame = transform.TransformDirection(moveThisFrame);

        playerController.SimpleMove(moveThisFrame);
    }

     private void FootStepPlayer(float moveX, float moveZ)
    {
        footstepTimer += Time.deltaTime;
        
        if ((Mathf.Abs(moveX) > 0.1f || Mathf.Abs(moveZ) > 0.1f) && footstepTimer > footstepInterval)
    {
        PlayFootstepSound();
        footstepTimer = 0f;
    }
}

    private void PlayFootstepSound()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 2f, groundLayer))
        {
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Ground"))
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
                    case "MetalGround":
                        footstepAudioSource.clip = metalClip;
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

