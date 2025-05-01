using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityAreaPoint : GravityArea
{
    //[SerializeField] private Vector3 center;
    [SerializeField] private Transform gravityAreaCenter;
    [SerializeField] private bool isInverse = false;

    public override Vector3 GetGravityDirection(GravityBody gravityBody)
    {
        // If the gravity should pull inwards or outwards
        if (isInverse == false)
        {
            return (gravityAreaCenter.position - gravityBody.transform.position).normalized;
        }
        else
        {
            return (gravityBody.transform.position - gravityAreaCenter.position).normalized;
        }
    }
}
