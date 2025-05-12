using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class HouseDialogue : MonoBehaviour
{
    // dialogue video
    private VideoPlayer dialogue4Video;
    [SerializeField] private GameObject dialogue4Obj;

    // player and follow target 
    [SerializeField] private GameObject OtherCamera; // secondary camera 
    private GameObject player;
    private GameObject followTarget;
    private PlayerController playerController; // player controller script

    // game objects 
    [SerializeField] private GameObject collider1;
    [SerializeField] private GameObject collider2; 
    [SerializeField] private AudioSource glob;

    // time shifter
    [SerializeField] private GameObject TimeShifter;
    private TimeShiftController timeShiftController;

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        followTarget = GameObject.Find("Follow Target");

        playerController = player.GetComponent<PlayerController>();
        dialogue4Video = dialogue4Obj.GetComponent<VideoPlayer>();
        timeShiftController = TimeShifter.GetComponent<TimeShiftController>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            glob.Play();
           DialogueSequence();
        }
    }

    private void DialogueSequence()
    {
        OtherCamera.SetActive(true);
        followTarget.SetActive(false);
        playerController.enabled = false;
        dialogue4Video.Play();
    }

    void Update()
    {
        if (!dialogue4Video.isPlaying && dialogue4Video.frame > 0)
        {
            dialogue4Obj.SetActive(false);
            OtherCamera.SetActive(false);
            playerController.enabled = true;
            followTarget.SetActive(true);

            collider1.SetActive(false);
            collider2.SetActive(false);

            timeShiftController.active = true;
        }
    }

}
