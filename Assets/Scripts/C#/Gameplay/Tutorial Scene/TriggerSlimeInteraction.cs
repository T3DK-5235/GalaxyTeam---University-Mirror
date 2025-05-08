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

        if (!dialogue4Video.isPlaying && dialogue4Video.frame > 0)
        {
            dialogue4Obj.SetActive(false);
            playerController.enabled = true;
        }

    }

    private void TimeShift()
    {
        playerController.enabled = false;
        followTarget.SetActive(false);
        OtherCamera.SetActive(true);

        timeShiftController.active = true;
        Debug.Log("Set timeShiftController.active to true: " + timeShiftController.active);

        StartCoroutine(DialogueSequence());
    }

    private IEnumerator DialogueSequence()
    {
        yield return new WaitForSeconds(8);
        gameObject.GetComponent<SphereCollider>().enabled = false;
        OtherCamera.SetActive(false);
        followTarget.SetActive(true);
        dialogue4Video.Play();
    }
}
