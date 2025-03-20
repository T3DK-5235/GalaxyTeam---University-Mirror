using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityAreaPoint : GravityArea
{
    //[SerializeField] private Vector3 center;
    [SerializeField] Transform gravityAreaCenter;

    public override Vector3 GetGravityDirection(GravityBody gravityBody)
    {
        //return (center - gravityBody.transform.position).normalized;
        return (gravityAreaCenter.position - gravityBody.transform.position).normalized;
    }
}
