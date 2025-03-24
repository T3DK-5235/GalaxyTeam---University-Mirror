using UnityEngine;

public class TimeShiftController : MonoBehaviour
{
    [Header("Shader Effect Settings")]
    [SerializeField] Material[] materials;
    [SerializeField] Transform centerPoint;
    [SerializeField] float maxExpansionSize = 10000.0f;
    [SerializeField] float expansionSpeed = 1.0f;
    [SerializeField] float falloff = 1.0f;

    private float currentRadius = 0.0f;

    private void Update()
    {
        if (centerPoint == null || materials == null)
            return;

        // Increase radius over time
        if (currentRadius < maxExpansionSize)
            currentRadius += expansionSpeed * Time.deltaTime;

        // Update each material
        foreach (Material material in materials)
        {
            material.SetVector("_ShiftCenter", centerPoint.position);
            material.SetFloat("_ShiftRadius", currentRadius);
            material.SetFloat("_ShiftFalloff", falloff);
        }
    }

    public void ResetEffect()
    {
        currentRadius = 0.0f;
    }
}
