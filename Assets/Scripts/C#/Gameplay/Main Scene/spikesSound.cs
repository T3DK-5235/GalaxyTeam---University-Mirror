using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spikesSound : MonoBehaviour
{
    [SerializeField] private AudioSource spikeSound;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            spikeSound.Play();
        }
    }
}
