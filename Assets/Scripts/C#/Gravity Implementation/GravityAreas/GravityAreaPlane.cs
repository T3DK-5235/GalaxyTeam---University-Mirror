using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityAreaPlane : GravityArea
{
    public override Vector3 GetGravityDirection(GravityBody gravityBody)
    {
        return -transform.up;
    }
}
