using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class TriggerSlimeInteraction : MonoBehaviour
{
    [SerializeField] private GameObject TimeShifter;
    private TimeShiftController timeShiftController;

    [SerializeField] private GameObject InteractUI;

    private VideoPlayer dialogue4Video;
    [SerializeField] private GameObject dialogue4Obj;

    private bool PlayerNearSlime = false;

    // player and follow target 
    [SerializeField] private GameObject OtherCamera; // secondary camera 
    private GameObject player;
    private GameObject followTarget;
    private PlayerController playerController; // player controller script
    private CameraController cameraController; // player controller script

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        followTarget = GameObject.Find("Follow Target");

        playerController = player.GetComponent<PlayerController>();
        cameraController = followTarget.GetComponent<CameraController>();

        dialogue4Video = dialogue4Obj.GetComponent<VideoPlayer>();
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            InteractUI.SetActive(true);
            PlayerNearSlime = true;
        }
    }

    private void Update()
    {
        if (PlayerNearSlime && Input.GetKeyDown(KeyCode.E))
        {
            InteractUI.SetActive(false);
            TimeShift();
        }

        if (dialogue4Video.isPlaying && dialogue4Video.frame == (long)dialogue4Video.frameCount)
        {
            dialogue4Obj.SetActive(false);   

            OtherCamera.SetActive(false);
            playerController.enabled = true;
            followTarget.SetActive(true);

        }
    }

    private void TimeShift()
    {
        gameObject.GetComponent<SphereCollider>().enabled = false;

        playerController.enabled = false;
        followTarget.SetActive(false);
        OtherCamera.SetActive(true);

        timeShiftController.active = true;

        StartCoroutine(DialogueSequence());
    }

    private IEnumerator DialogueSequence()
    {
        yield return new WaitForSeconds(8);
        dialogue4Video.Play();
    }
}
