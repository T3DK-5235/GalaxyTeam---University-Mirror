using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GlobInteraction : MonoBehaviour
{
    // UI
    [SerializeField] private GameObject interactUI;
    [SerializeField] private GameObject pickupUI;


    // time shifter
    [SerializeField] private GameObject TimeShifter;
    private TimeShiftController timeShiftController;

    // glob
    private SphereCollider sphereCollider;
    [SerializeField] private AudioSource globSound;
    private bool PlayerNearSlime = false;

    // audio
    [SerializeField] private AudioSource alarmSound;

    // input
    PlayerInputActions playerControls;
    private InputAction interactAction;

    private void OnEnable()
    {
        interactAction = playerControls.Player.ToggleTime;
        interactAction.Enable();
    }

    private void OnDisable()
    {
        interactAction.Disable();
    }

    void Awake()
    {
        timeShiftController = TimeShifter.GetComponent<TimeShiftController>();
        sphereCollider = gameObject.GetComponent<SphereCollider>();

        playerControls = new PlayerInputActions();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            interactUI.SetActive(true);
            PlayerNearSlime = true;
        }
    }

   

    private void Update()
    {
        if (PlayerNearSlime && (Input.GetKeyDown(KeyCode.E) || interactAction.WasPressedThisFrame())) // if player is near the slime and presses e 
        {
            globSound.Play();
            sphereCollider.enabled = false;
            interactUI.SetActive(false);
            TimeShift();
            gameObject.GetComponent<SphereCollider>().enabled = false;
            PlayerNearSlime = false;
        }

    }

    private void TimeShift()
    {
        timeShiftController.active = true;
        alarmSound.Play();
        pickupUI.SetActive(true);
        StartCoroutine(UIgone());
    }

    private IEnumerator UIgone()
    {
        yield return new WaitForSeconds(4);
        pickupUI.SetActive(false);
    }

}
