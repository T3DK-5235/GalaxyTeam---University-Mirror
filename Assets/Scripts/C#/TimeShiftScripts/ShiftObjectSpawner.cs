using UnityEditor;
using UnityEngine;

public class ShiftObjectSpawner : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool visibleInPresent = true;
    [SerializeField] private bool visibleInPast = true;

    private Material material;

    private void Awake()
    {
        // Pull objects material
        material = GetComponent<Renderer>().material;

        // Register this material to the ShiftManager
        ShiftManager.Register(material);

        // Update material
        material.SetInt("_ObjectVisibileInCurrent", visibleInPresent ? 1 : 0);
        material.SetInt("_ObjectVisibileInPast", visibleInPast ? 1 : 0);
        material.renderQueue = 3100;
    }

    private void Update()
    {
       
    }

    bool sphereSD(Vector3 _pos, Vector3 _shiftCenter, float _shiftRadius)
    {
        return Vector3.Distance(_pos, _shiftCenter) < _shiftRadius ? true : false;
    }
}