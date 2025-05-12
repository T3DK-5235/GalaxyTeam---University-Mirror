using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeGlob : MonoBehaviour
{
    // UI
    [SerializeField] private GameObject spikeUI;

    // glob
    private SphereCollider sphereCollider;
    [SerializeField] private AudioSource globSound;
    private bool PlayerNearSlime = false;

    // save point
    [SerializeField] private GameObject savePoint;

    // time shifter
    [SerializeField] private GameObject TimeShifter;
    private TimeShiftController timeShiftController;

    void Awake()
    {
        timeShiftController = TimeShifter.GetComponent<TimeShiftController>();
        sphereCollider = gameObject.GetComponent<SphereCollider>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            spikeUI.SetActive(true);
            PlayerNearSlime = true;
        }
    }

    private void Update()
    {
        if (PlayerNearSlime && Input.GetKeyDown(KeyCode.E)) // if player is near the slime and presses e 
        {
            globSound.Play();
            timeShiftController.active = true;
            savePoint.SetActive(true);
            sphereCollider.enabled = false;
            spikeUI.SetActive(false);
            gameObject.GetComponent<SphereCollider>().enabled = false;
            PlayerNearSlime = false;
        }
    }

}