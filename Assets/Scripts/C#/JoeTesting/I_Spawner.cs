using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface I_Spawner
{
    GameObject GetSpawnedObject();
    void DestroySpawnedObject();
}