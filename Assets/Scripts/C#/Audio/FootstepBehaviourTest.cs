using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootstepBehaviourTest : MonoBehaviour
{
    [SerializeField] private float footstepInterval = 0.5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Animator playerAnimator;

    // Audio sources
    [SerializeField] private AudioSource footstepAudioSource;
    [SerializeField] private AudioClip grassClip;
    [SerializeField] private AudioClip dirtClip;
    [SerializeField] private AudioClip stoneClip;
    [SerializeField] private AudioClip woodClip;

    private float footstepTimer;
    private bool isFootstepPlaying = false; 
    
    private void Update()
    {
        bool isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S);

        bool isGrounded = playerAnimator != null && playerAnimator.GetBool("IsGrounded");

        footstepTimer += Time.deltaTime;

        if (isGrounded && isMoving && footstepTimer >= footstepInterval)
        {
            if (!isFootstepPlaying) 
            {
                PlayFootstepSound();
                footstepTimer = 0f;
            }
        }
        else if (!isMoving || !isGrounded) 
        {
            StopFootstepSound();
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

                if (footstepAudioSource.clip != null && !footstepAudioSource.isPlaying)
                {
                    isFootstepPlaying = true; 
                    footstepAudioSource.Play();
                }
            }
        }
    }

    private void StopFootstepSound()
    {
        if (footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Stop();
            isFootstepPlaying = false;  
        }
    }
}
