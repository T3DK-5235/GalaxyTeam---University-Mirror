using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrashTimeShift : MonoBehaviour
{

     // time shifter
    [SerializeField] private GameObject TimeShifter;
    private TimeShiftController timeShiftController;

    void Start()
    {
        TimeShifter.GetComponent<TimeShiftController>().active = true;
    }
    
}
