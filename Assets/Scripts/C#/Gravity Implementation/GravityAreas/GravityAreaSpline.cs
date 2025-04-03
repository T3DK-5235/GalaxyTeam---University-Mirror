using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

public class GravityAreaSpline : GravityArea
{
    //[SerializeField] private Vector3 center;
    [SerializeField] SplineContainer gravityAreaSpline;

    [SerializeField] Transform nearestPointOnSpline;
    //private SplineContainer centralSpline;

    Vector3 pointAtNearest;

    public override Vector3 GetGravityDirection(GravityBody gravityBody)
    {
        return (pointAtNearest * -1);
    }

    // Unlike other gravity areas, uses a collision detection based on a spline extrusion rather than a primitive shape collider
    private void OnTriggerStay(Collider other)
    {

        float4 nearest = new float4(0, 0, 0, float.PositiveInfinity);

        // Getting the nearest spline point to the provided collider.
        using NativeSpline native = new NativeSpline(gravityAreaSpline.Spline, gravityAreaSpline.transform.localToWorldMatrix);
        float nearestSplinePoint = SplineUtility.GetNearestPoint(native, other.transform.position, out float3 point, out float time);

        if (nearestSplinePoint < nearest.w)
        {
            nearest = new float4(point, nearestSplinePoint);
        }

        nearestPointOnSpline.position = nearest.xyz;
        pointAtNearest = (other.transform.position - nearestPointOnSpline.position).normalized;
    }
}
