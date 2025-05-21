using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class TriggerSlimeInteraction : MonoBehaviour
{
    // time shifter
    [SerializeField] private GameObject TimeShifter;
    private TimeShiftController timeShiftController;

    // UI
    [SerializeField] private GameObject InteractUI;

    // dialogue video
    private VideoPlayer dialogue4Video;
    [SerializeField] private GameObject dialogue4Obj;

    // player and follow target 
    [SerializeField] private GameObject OtherCamera; // secondary camera 
    private GameObject player;
    private GameObject followTarget;
    private PlayerController playerController; // player controller script

    // other gameplay stuff
    private bool PlayerNearSlime = false;
    [SerializeField] private BoxCollider buttonCollider;
    private SphereCollider slimeCollider;

    // glob
    [SerializeField] private AudioSource globSound;

    // input
    private PlayerInputActions playerInputActions;
    private InputAction interactAction;

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        followTarget = GameObject.Find("Follow Target");

        playerController = player.GetComponent<PlayerController>();

        dialogue4Video = dialogue4Obj.GetComponent<VideoPlayer>();

        timeShiftController = TimeShifter.GetComponent<TimeShiftController>();

        slimeCollider = gameObject.GetComponent<SphereCollider>();

        playerInputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        interactAction = playerInputActions.Player.ToggleTime;
        interactAction.Enable();
    }

    private void OnDisable()
    {
        interactAction.Disable();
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
        if (PlayerNearSlime && interactAction.WasPressedThisFrame()) // if player is near the slime and presses e 
        {
            globSound.Play();
            slimeCollider.enabled = false;
            InteractUI.SetActive(false);
            TimeShift();
            gameObject.GetComponent<SphereCollider>().enabled = false;
            PlayerNearSlime = false;
        }

        if (!dialogue4Video.isPlaying && dialogue4Video.frame > 0)
        {
            dialogue4Obj.SetActive(false);
            playerController.enabled = true;
            OtherCamera.SetActive(false);
            followTarget.SetActive(true);

            buttonCollider.enabled = true; // button collider now enabled for player to press
        }

    }

    private void TimeShift()
    {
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
