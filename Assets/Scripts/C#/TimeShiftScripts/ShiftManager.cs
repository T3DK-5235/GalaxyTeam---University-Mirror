using System.Collections.Generic;
using UnityEngine;

public class ShiftManager : MonoBehaviour
{
    [Space]
    [Header("Materials Affected")]
    [SerializeField] private List<Material> materials = new List<Material>();

    public static List<Material> RegisteredMaterials {  get; private set; } = new List<Material>();
    public static List<TimeShiftController> ShiftControllers { get; private set; } = new List<TimeShiftController>();

    // Add all materials to the list from inspector
    private void Awake()
    {
        foreach (var mat in materials)
        {
            Register(mat);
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