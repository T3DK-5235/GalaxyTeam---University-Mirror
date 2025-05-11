using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

public class RotatingBeam : MonoBehaviour
{
    [SerializeField] private bool playerRotationHandler;
    [SerializeField] private GameObject objToRotate;
    [SerializeField] private Transform objRotatingPoint;
    [SerializeField] private int rotationSpeed = 5;

    // Used to auto rotate camera and player to make jumping easier
    [SerializeField] SplineContainer cameraLockSpline;
    [SerializeField] Transform nearestPointOnSpline;

    [SerializeField] private GameObject cameraFollowTarget;
    private List<GameObject> objectsToRotate;

    
    // If the rotation is not smooth
    // [SerializeField] private Boolean hasStutter; 
    // [SerializeField] private float stutterInterval = 2f; 

    public void Awake()
    {
        GameObject camera = GameObject.FindGameObjectsWithTag("MainCamera")[0];
        cameraFollowTarget = camera.transform.parent.gameObject;

        objectsToRotate = new List<GameObject>();
        //if (hasStutter) { InvokeRepeating("StutterRotate", 0.0f, stutterInterval); }
    }

    public void FixedUpdate()
    {
        //if (!hasStutter) { objToRotate.transform.RotateAround(objRotatingPoint.transform.position, new Vector3(0, 1, 0), (10 * rotationSpeed) * Time.deltaTime); }

        if (playerRotationHandler == false)
        {
            objToRotate.transform.RotateAround(objRotatingPoint.transform.position, objRotatingPoint.up, (10 * rotationSpeed) * Time.deltaTime);
        }
        else
        {
            for (int i = 0; i < objectsToRotate.Count; i++)
            {
                Vector3 objectForward = objectsToRotate[i].transform.forward;

                objectsToRotate[i].transform.RotateAround(objRotatingPoint.transform.position, objRotatingPoint.up, (10 * rotationSpeed) * Time.deltaTime);
            }
        }

        // for (int i = 0; i < objectsToRotate.Count; i++)
        // {
        //     Vector3 objectForward = objectsToRotate[i].transform.forward;

        //     //if (objectsToRotate[i].tag == "Player") { cameraFollowTarget.getRotateDirection() }

        //     objectsToRotate[i].transform.RotateAround(objRotatingPoint.transform.position, objRotatingPoint.up, (10 * rotationSpeed) * Time.deltaTime);

        //     // if (objectsToRotate[i].tag == "Player")
        //     // {
        //     //     float4 nearest = new float4(0, 0, 0, float.PositiveInfinity);

        //     //     // Getting the nearest spline point to the provided collider.
        //     //     using NativeSpline native = new NativeSpline(cameraLockSpline.Spline, cameraLockSpline.transform.localToWorldMatrix);
        //     //     float nearestSplinePoint = SplineUtility.GetNearestPoint(native, objectsToRotate[i].transform.position, out float3 point, out float time);

        //     //     if (nearestSplinePoint < nearest.w)
        //     //     {
        //     //         nearest = new float4(point, nearestSplinePoint);
        //     //     }

        //     //     nearestPointOnSpline.position = nearest.xyz;

        //     //     //objectsToRotate[i].transform.Rotate(objectsToRotate[i].transform.up, 180, Space.Self);
        //     //     //objectsToRotate[i].transform.forward = objectForward;
        //     //     //cameraFollowTarget.transform.rotation *= Quaternion.AngleAxis(cameraFollowTarget.GetComponent<CameraController>().getRotateDirection().x * 40 * Time.deltaTime, Vector3.up);
        //     //     //cameraFollowTarget.transform.rotation *= Quaternion.AngleAxis(-(cameraFollowTarget.GetComponent<CameraController>().getRotateDirection().x * 40 * Time.deltaTime), Vector3.right);
        //     //     objectsToRotate[i].transform.LookAt(nearestPointOnSpline.position);
        //     //     cameraFollowTarget.transform.LookAt(nearestPointOnSpline.position);
        //     // }
        // }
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
            //bool alreadyInList = false;
            // Debug.Log("Detected Player");
            // collider.transform.parent = objToRotate.transform;
            //collider.transform.RotateAround(objRotatingPoint.transform.position, new Vector3(0, 1, 0), (10 * rotationSpeed) * Time.deltaTime);
            // for (int i = 0; i < objectsToRotate.Count; i++)
            // {
            //     // If the object is already in the list
            //     if(objectsToRotate[i] == collider.gameObject) { alreadyInList = true; }
            // }
            
            // if (alreadyInList == false)
            // {
            //     objectsToRotate.Add(collider.gameObject);
            // }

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
