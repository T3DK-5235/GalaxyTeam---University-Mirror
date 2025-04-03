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

        //return (center - gravityBody.transform.position).normalized;
        //return (gravityBody.transform.position - gravityAreaCenter.position).normalized;
        return (pointAtNearest * -1);
    }

    private void OnTriggerStay(Collider other)
    {
        float4 nearest = new float4(0, 0, 0, float.PositiveInfinity);

        //Nearest spline point
        using var native = new NativeSpline(gravityAreaSpline.Spline, gravityAreaSpline.transform.localToWorldMatrix);
        float nearestSplinePoint = SplineUtility.GetNearestPoint(native, other.transform.position, out float3 p, out float t);

        if (nearestSplinePoint < nearest.w)
            nearest = new float4(p, nearestSplinePoint);

        nearestPointOnSpline.position = nearest.xyz;

        pointAtNearest = (other.transform.position - nearestPointOnSpline.position).normalized;
    }
}
