using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityAreaInversePoint : GravityArea
{
    //[SerializeField] private Vector3 center;
    [SerializeField] Transform gravityAreaCenter;

    public override Vector3 GetGravityDirection(GravityBody gravityBody)
    {
        //return (center - gravityBody.transform.position).normalized;
        return (gravityBody.transform.position - gravityAreaCenter.position).normalized;
    }
}
