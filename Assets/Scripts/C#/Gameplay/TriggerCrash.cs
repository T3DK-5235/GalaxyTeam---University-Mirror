using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerCrash : MonoBehaviour // script that controls the button triggering the crash 
{
    [SerializeField] private GameObject TimeShifter;
    private TimeShiftController timeShiftController;

    private void Start()
    {
        timeShiftController = TimeShifter.GetComponent<TimeShiftController>();
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            TimeShift();
        }
    }

    private void TimeShift()
    {
        timeShiftController.active = true;
    }
}
