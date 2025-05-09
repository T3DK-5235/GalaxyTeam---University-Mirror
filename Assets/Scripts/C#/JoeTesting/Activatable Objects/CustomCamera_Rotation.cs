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
        LOCK_AXIS
    }
    [SerializeField] private LockState currentLockState;
    [SerializeField] private int additionalCameraOffset = 8;

    // Used to auto rotate camera and player to make jumping easier
    [SerializeField] private SplineContainer cameraLockSpline;
    [SerializeField] private Transform nearestPointOnSpline;

    [SerializeField] private GameObject cameraFollowTarget;
    [SerializeField] private GameObject player;
    
    // Adjust camera so parkour is easier
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            cameraFollowTarget.GetComponent<CameraController>().AdjustOffset(-additionalCameraOffset);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            cameraFollowTarget.GetComponent<CameraController>().AdjustOffset(additionalCameraOffset);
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
            }
        }
    }

    private void UpdateRotationAround()
    {
        float4 nearest = new float4(0, 0, 0, float.PositiveInfinity);

        // Getting the nearest spline point to the provided collider.
        using NativeSpline native = new NativeSpline(cameraLockSpline.Spline, cameraLockSpline.transform.localToWorldMatrix);
        float nearestSplinePoint = SplineUtility.GetNearestPoint(native, player.transform.position, out float3 point, out float time);

        if (nearestSplinePoint < nearest.w)
        {
            nearest = new float4(point, nearestSplinePoint);
        }

        nearestPointOnSpline.position = nearest.xyz;

        player.transform.LookAt(nearestPointOnSpline.position);
        cameraFollowTarget.transform.LookAt(nearestPointOnSpline.position);
    }
}
