using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobInteraction : MonoBehaviour
{
    // UI
    [SerializeField] private GameObject interactUI;
    [SerializeField] private GameObject pickupUI;
    bool pickupActive = false;

    // time shifter
    [SerializeField] private GameObject TimeShifter;
    private TimeShiftController timeShiftController;

    // glob
    private SphereCollider sphereCollider;
    [SerializeField] private AudioSource globSound;
    private bool PlayerNearSlime = false;

    // audio
    [SerializeField] private AudioSource alarmSound;

    void Awake()
    {
        timeShiftController = TimeShifter.GetComponent<TimeShiftController>();
        sphereCollider = gameObject.GetComponent<SphereCollider>();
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
        if (PlayerNearSlime && Input.GetKeyDown(KeyCode.E)) // if player is near the slime and presses e 
        {
            globSound.Play();
            sphereCollider.enabled = false;
            interactUI.SetActive(false);
            TimeShift();
            gameObject.GetComponent<SphereCollider>().enabled = false;
            PlayerNearSlime = false;
        }

        if (pickupActive && Input.GetKeyDown(KeyCode.Keypad2))
        {
            pickupUI.SetActive(false);
            pickupActive = false;
        }
    }

    private void TimeShift()
    {
        timeShiftController.active = true;
        alarmSound.Play();
        pickupUI.SetActive(true);
        pickupActive = true;
    }

}
