using System;
using UnityEngine;

public class TimeShiftController : MonoBehaviour
{
    [Space]
    [Header("Materials Effected")]
    [SerializeField] Material[] materials;

    [Space]
    [Header("Shader Effect Settings")]
    [SerializeField] Transform centerPoint;
    [SerializeField] float maxExpansionSize = 10000.0f;
    [SerializeField] float expansionSpeed = 1.0f;
    [SerializeField] float glowIntensity = 0.0f;
    [SerializeField] float falloff = 1.0f;
    [SerializeField] float startRadius = 0.0f;
    [SerializeField] float edgeWidth = 0.0f;

    [Space]
    [Header("Shader Effect Stats")]
    [SerializeField] bool active = false;
    [SerializeField] bool shiftingToPast = true;
    private float currentRadius = 0.0f;

    private void Awake()
    {
        InitializeEffect();
    }

    private void Update()
    {
        InputCheck();

        if (!active || centerPoint == null || materials == null)
            return;

        UpdateRadius();
    }

    private void UpdateRadius()
    {
        // Update radius over time
        if (shiftingToPast)
            currentRadius += currentRadius < maxExpansionSize ? expansionSpeed * Time.deltaTime : 0;
        else
            currentRadius -= currentRadius > 0 ? expansionSpeed * Time.deltaTime : 0;

        UpdateMaterials(material => material.SetFloat("_ShiftRadius", currentRadius));
    }

    private void InputCheck()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            active = !active;
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            shiftingToPast = !shiftingToPast;
            UpdateMaterials(material => material.SetInt("_ShiftingToPast", shiftingToPast ? 1 : 0));
        }
    }

    private void UpdateMaterials(Action<Material> updateAction)
    {
        foreach (Material material in materials)
        {
            updateAction?.Invoke(material);
        }
    }

    private void InitializeEffect()
    {
        currentRadius = startRadius;
        UpdateMaterials(material =>
        {
            material.SetFloat("_ShiftRadius", currentRadius);
            material.SetFloat("_ShiftFalloff", falloff);
            material.SetFloat("_ShiftEdgeGlowIntensity", glowIntensity);
            material.SetVector("_ShiftCenter", centerPoint.position);
            material.SetInt("_ShiftingToPast", shiftingToPast ? 1 : 0);
            material.SetFloat("_ShiftEdgeWidth", edgeWidth);
        });
    }

    public void ResetEffect()
    {
        currentRadius = startRadius;
        UpdateMaterials(material => material.SetFloat("_ShiftRadius", currentRadius));
    }
    void OnDisable() { ResetEffect(); }
    void OnApplicationQuit() { ResetEffect(); }
}
