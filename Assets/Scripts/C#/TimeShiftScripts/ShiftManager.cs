using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ShiftManager : MonoBehaviour
{
    [Space]
    [Header("Materials Affected")]
    [SerializeField] private List<Material> materials = new List<Material>();

    public static List<Material> RegisteredMaterials {  get; private set; } = new List<Material>();
    public static List<TimeShiftController> ShiftControllers { get; private set; } = new List<TimeShiftController>();

    public static bool updateMats;

    private void Awake()
    {
        foreach (Material mat in materials)
        {
            Register(mat);
        }

        updateMats = false;
    }

    private void Start()
    {
        List<Vector4> points = new List<Vector4>();
        foreach (TimeShiftController controller in ShiftControllers)
        {
            if (controller == null) continue;

            Vector3 pos = controller.centerPoint.position;
            Vector4 point = new Vector4(pos.x, pos.y, pos.z, controller.currentRadius);
            points.Add(point);
        }

        foreach (Material material in RegisteredMaterials)
        {
            material.SetInt("_ShiftPointCount", ShiftControllers.Count);
            material.SetVectorArray("_ShiftPoints", points.ToArray());
        }
    }

    private void LateUpdate()
    {
        updateMaterials();
    }

    public static void ForceUpdateMaterials()
    {
        updateMats = true;
        updateMaterials();
    }

    private static void updateMaterials()
    {
        if (updateMats)
        {
            List<Vector4> points = new List<Vector4>();
            foreach (TimeShiftController controller in ShiftControllers)
            {
                if (controller == null) continue;

                Vector3 pos = controller.centerPoint.position;
                Vector4 point = new Vector4(pos.x, pos.y, pos.z, controller.currentRadius);
                points.Add(point);
            }

            foreach (Material material in RegisteredMaterials)
            {
                material.SetInt("_ShiftPointCount", ShiftControllers.Count);
                material.SetVectorArray("_ShiftPoints", points.ToArray());
            }

            updateMats = false;
        }
    }

    // Register Materials to the static list
    public static void Register(Material mat)
    {
        if (mat != null && !RegisteredMaterials.Contains(mat))
            RegisteredMaterials.Add(mat);
    }

    // Register ShiftController to the static list
    public static void Register(TimeShiftController controller)
    {
        if (controller != null && !ShiftControllers.Contains(controller))
            ShiftControllers.Add(controller);
    }
}