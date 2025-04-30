using System;
using UnityEngine;

public class TimeShiftController : MonoBehaviour
{
    [Space]
    [Header("Shader Effect Settings")]
    [SerializeField] Transform centerPoint;
    [SerializeField] float maxExpansionSize = 10000.0f;
    [SerializeField] float expansionSpeed = 1.0f;
    [SerializeField] float glowIntensity = 0.0f;
    [SerializeField] float startRadius = 0.0f;
    [SerializeField] float edgeWidth = 0.0f;

    [Space]
    [Header("Shader Effect Stats")]
    [SerializeField] bool active = false;
    [SerializeField] bool shiftingToPast = true;
    [HideInInspector] public float currentRadius = 0.0f;

    private Transform lastCenterPoint;
    private float lastRadius;

    private void Awake()
    {
        InitializeEffect();
        lastCenterPoint = centerPoint;
    }

    private void Update()
    {
        InputCheck();      
    }

    private void FixedUpdate()
    {
        if (centerPoint == null || ShiftManager.RegisteredMaterials == null) return;

        if (centerPoint.position != lastCenterPoint.position)
        {
            UpdateMaterials(material => material.SetVector("_ShiftCenter", centerPoint.position));
            lastCenterPoint.position = centerPoint.position;
        }

        if (!active) return;

        UpdateRadius();
    }

    private void UpdateRadius()
    {
        // Update radius over time
        if (shiftingToPast)
            currentRadius += currentRadius < maxExpansionSize ? expansionSpeed * Time.deltaTime : 0;
        else
            currentRadius -= currentRadius > 0 ? expansionSpeed * Time.deltaTime : 0;

        if (currentRadius != lastRadius)
        { 
            UpdateMaterials(material => material.SetFloat("_ShiftRadius", currentRadius));
            lastRadius = currentRadius;
        }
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
            if (ShiftManager.RegisteredMaterials == null) 
                return;
            UpdateMaterials(material => material.SetInt("_ShiftingToPast", shiftingToPast ? 1 : 0));
        }
    }

    private void UpdateMaterials(Action<Material> updateAction)
    {
        foreach (Material material in ShiftManager.RegisteredMaterials)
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
}
