using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class TriggerCrash : MonoBehaviour // script that controls the intro scene gameplay 
{

    private VideoPlayer dialogue3Video;
    [SerializeField] private GameObject dialogue3Obj;

    // player and follow target 
    [SerializeField] private GameObject OtherCamera; // secondary camera 
    private GameObject player;
    private GameObject followTarget;
    private PlayerController playerController; // player controller script

    private void Awake()
    {
        dialogue3Video = dialogue3Obj.GetComponent<VideoPlayer>();
        Debug.Log(dialogue3Video.frameCount);

        player = GameObject.FindWithTag("Player");
        followTarget = GameObject.Find("Follow Target");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            player.SetActive(false);
            followTarget.SetActive(false);
            OtherCamera.SetActive(true);
            dialogue3Video.Play();
        }
    }

    void Update()
    {
        if (!dialogue3Video.isPlaying && dialogue3Video.frame > 0)
        {
            dialogue3Obj.SetActive(false);
            gameObject.GetComponent<SphereCollider>().enabled = false;

            OtherCamera.SetActive(false);
            player.SetActive(true);
            followTarget.SetActive(true);
        }
    }


}
