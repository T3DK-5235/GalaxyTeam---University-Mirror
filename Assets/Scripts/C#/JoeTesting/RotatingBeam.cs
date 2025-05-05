using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingBeam : MonoBehaviour
{
    [SerializeField] private GameObject objToRotate;
    [SerializeField] private Transform objRotatingPoint;
    [SerializeField] private int rotationSpeed = 5;
    private List<GameObject> objectsToRotate;
    
    // If the rotation is not smooth
    // [SerializeField] private Boolean hasStutter; 
    // [SerializeField] private float stutterInterval = 2f; 

    public void Awake()
    {
        objectsToRotate = new List<GameObject>();
        //if (hasStutter) { InvokeRepeating("StutterRotate", 0.0f, stutterInterval); }
    }

    public void FixedUpdate()
    {
        //if (!hasStutter) { objToRotate.transform.RotateAround(objRotatingPoint.transform.position, new Vector3(0, 1, 0), (10 * rotationSpeed) * Time.deltaTime); }
        objToRotate.transform.RotateAround(objRotatingPoint.transform.position, objRotatingPoint.up, (10 * rotationSpeed) * Time.deltaTime);

        for (int i = 0; i < objectsToRotate.Count; i++)
        {
            objectsToRotate[i].transform.RotateAround(objRotatingPoint.transform.position, objRotatingPoint.up, (10 * rotationSpeed) * Time.deltaTime);
        }
    }

    private void StutterRotate()
    {
        objToRotate.transform.RotateAround(objRotatingPoint.transform.position, objRotatingPoint.up, (250 * rotationSpeed) * Time.deltaTime);
    }

    void OnTriggerEnter(Collider collider)
    {
        Debug.Log("Detected Collision");
        if (collider.gameObject.tag == "Player" ||
        collider.gameObject.tag == "PlayerProxy")
        {
            // Debug.Log("Detected Player");
            // collider.transform.parent = objToRotate.transform;
            //collider.transform.RotateAround(objRotatingPoint.transform.position, new Vector3(0, 1, 0), (10 * rotationSpeed) * Time.deltaTime);
            objectsToRotate.Add(collider.gameObject);
        }   
    }

    void OnTriggerExit(Collider collider)
    {
        // AttachedObject is used for when a player picks up a cube from the button
        if (collider.gameObject.tag == "Player" ||
        collider.gameObject.tag == "PlayerProxy")
        {
            objectsToRotate.Remove(collider.gameObject);
        }
    }
}
