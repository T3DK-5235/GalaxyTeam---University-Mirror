using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootstepBehaviourTest : MonoBehaviour
{
    [SerializeField] private float footstepInterval = 0.5f;
    [SerializeField] private LayerMask groundLayer;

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

    void Update()
    {
        if (!IsGrounded())
            return;

        Vector3 horizontalVelocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
        float speed = horizontalVelocity.magnitude;

        footstepTimer += Time.deltaTime;

        if (speed > 0.1f && footstepTimer > footstepInterval)
        {
            PlayFootstepSound();
            footstepTimer = 0f;
        }
        else if (speed <= 0.1f && footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Stop();
        }
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayer);
    }

    private void PlayFootstepSound()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 2f, groundLayer))
        {
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("GroundSurface"))
            {
                bool validSurface = true;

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
                        validSurface = false;
                        break;
                }

                if (validSurface && !footstepAudioSource.isPlaying)
                {
                    footstepAudioSource.Play();
                }
            }
        }
    }
}
