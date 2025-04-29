using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingBeam : MonoBehaviour
{
    [SerializeField] private GameObject objToRotate;
    [SerializeField] private Transform objRotatingPoint;
    [SerializeField] private int rotationSpeed = 5;
    // If the rotation is not smooth
    // [SerializeField] private Boolean hasStutter; 
    // [SerializeField] private float stutterInterval = 2f; 

    public void Awake()
    {
        //if (hasStutter) { InvokeRepeating("StutterRotate", 0.0f, stutterInterval); }
    }

    public void Update()
    {
        //if (!hasStutter) { objToRotate.transform.RotateAround(objRotatingPoint.transform.position, new Vector3(0, 1, 0), (10 * rotationSpeed) * Time.deltaTime); }
        objToRotate.transform.RotateAround(objRotatingPoint.transform.position, new Vector3(0, 1, 0), (10 * rotationSpeed) * Time.deltaTime);
    }

    private void StutterRotate()
    {
        objToRotate.transform.RotateAround(objRotatingPoint.transform.position, new Vector3(0, 1, 0), (250 * rotationSpeed) * Time.deltaTime);
    }
}
