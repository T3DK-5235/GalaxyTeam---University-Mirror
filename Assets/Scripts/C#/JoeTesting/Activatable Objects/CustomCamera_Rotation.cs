using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

public class CustomCamera_Rotation : MonoBehaviour
{
    private enum LockState
    {
        NONE,
        ROTATE_AROUND,
        SIDE_ON
    }
    [SerializeField] private LockState currentLockState;
    [SerializeField] private int additionalCameraOffset;

    // Used to auto rotate camera and player to make jumping easier
    [SerializeField] private SplineContainer cameraLockSpline;
    [SerializeField] private Transform nearestPointOnSpline;

    [SerializeField] private GameObject cameraFollowTarget;
    [SerializeField] private GameObject player;
    private bool extendedCamera;
    private GameObject camera;
    
    void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0];
        camera = GameObject.FindGameObjectsWithTag("MainCamera")[0];
        cameraFollowTarget = camera.transform.parent.gameObject;
        extendedCamera = false;
    }

    // Adjust camera so parkour is easier
    private void OnTriggerEnter(Collider other)
    {
        // if (other.gameObject.tag == "Player")
        // {
        //     cameraFollowTarget.GetComponent<CameraController>().AdjustOffset(-additionalCameraOffset);
        //     cameraFollowTarget.GetComponent<CameraController>().TogglePlayerLockedCamera(false);

        //     // if (currentLockState == LockState.SIDE_ON) 
        //     // { 
        //     //     UpdateSideOn();
        //     // }

        // }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            cameraFollowTarget.GetComponent<CameraController>().AdjustOffset(additionalCameraOffset);
            cameraFollowTarget.GetComponent<CameraController>().TogglePlayerLockedCamera(true);
            extendedCamera = false;
        }
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            switch(currentLockState)
            {
                case LockState.ROTATE_AROUND:
                    UpdateRotationAround();
                    break;
                case LockState.SIDE_ON:
                    UpdateSideOn();
                    break;
            }
        }

        if (other.gameObject.tag == "Player" && extendedCamera == false)
        {
            cameraFollowTarget.GetComponent<CameraController>().AdjustOffset(-additionalCameraOffset);
            cameraFollowTarget.GetComponent<CameraController>().TogglePlayerLockedCamera(false);
            extendedCamera = true;
            // if (currentLockState == LockState.SIDE_ON) 
            // { 
            //     UpdateSideOn();
            // }

        }
    }

    private void UpdateRotationAround()
    {
        float4 nearest = new float4(0, 0, 0, float.PositiveInfinity);

        // Getting the nearest spline point to the provided collider.
        using NativeSpline native = new NativeSpline(cameraLockSpline.Spline, cameraLockSpline.transform.localToWorldMatrix);
        float nearestSplinePoint = SplineUtility.GetNearestPoint(native, player.transform.position, out float3 point, out float time);

        if (nearestSplinePoint < nearest.w) { nearest = new float4(point, nearestSplinePoint); }

        nearestPointOnSpline.position = nearest.xyz;

        player.transform.LookAt(nearestPointOnSpline.position);
        cameraFollowTarget.transform.LookAt(nearestPointOnSpline.position);
    }

    private void UpdateSideOn()
    {
        Debug.LogError("Currently not implemented.");
        // float4 nearest = new float4(0, 0, 0, float.PositiveInfinity);
        // using NativeSpline native = new NativeSpline(cameraLockSpline.Spline, cameraLockSpline.transform.localToWorldMatrix);
        // float nearestSplinePoint = SplineUtility.GetNearestPoint(native, player.transform.position, out float3 point, out float time);
        // if (nearestSplinePoint < nearest.w) { nearest = new float4(point, nearestSplinePoint); }
        // nearestPointOnSpline.position = nearest.xyz;

        // //cameraFollowTarget.transform.LookAt(nearestPointOnSpline.position);
        // //cameraFollowTarget.transform.position = Vector3.RotateTowards(cameraFollowTarget.transform.forward, nearestPointOnSpline.position, 2f, 0f);
        // //Debug.DrawLine(camera.transform.position, nearestPointOnSpline.position, Color.blue);
        // // Vector3 cameraDirection = camera.transform.position + nearestPointOnSpline.position;
        // // camera.transform.position = cameraDirection;

        // camera.transform.forward = -player.transform.right;
        // camera.transform.Rotate(camera.transform, 90f, 0f);


    }
}
