using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeShiftController : MonoBehaviour
{
    [Space]
    [Header("--== TURN ON INPUT CHECK FOR TESTING ==--")]
    [SerializeField] private bool inputCheck = false;

    [Space]
    [Header("Shader Effect Settings")]
    [SerializeField] public Transform centerPoint;
    [SerializeField] private float maxExpansionSize = 10000.0f;
    [SerializeField] private float expansionSpeed = 1.0f;
    [SerializeField] private float glowIntensity = 0.0f;
    [SerializeField] private float startRadius = 0.0f;
    [SerializeField] private float edgeWidth = 0.0f;

    [Space]
    [Header("Shader Effect Stats")]
    [SerializeField] public bool active = false;
    [SerializeField] private bool shiftingToPast = true;
     public float currentRadius = 0.0f;

    [Space]
    [Header("Input System")]
    [SerializeField] private PlayerInputActions playerInputActions;
    private InputAction toggleAction;

    private Vector3 lastCenterPoint;
    private float lastRadius;

    private void Awake()
    {
        InitializeEffect();
        lastCenterPoint = centerPoint.position;

        // Register shift controller to manager
        ShiftManager.Register(this);
    }

    private void OnEnable()
    {
        toggleAction = playerInputActions.Player.ToggleTime;
        toggleAction.Enable();
    }

    private void Update()
    {
        if (inputCheck)
            InputCheck();
    }

    private void FixedUpdate()
    {
        if (centerPoint == null || ShiftManager.RegisteredMaterials == null) return;

        if (centerPoint.position != lastCenterPoint)
        {
            ShiftManager.updateMats = true;
            lastCenterPoint = centerPoint.position;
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
            ShiftManager.updateMats = true;
            lastRadius = currentRadius;
        }
    }

    private void InputCheck()
    {
        if (toggleAction.WasPressedThisFrame())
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
            material.SetFloat("_ShiftEdgeGlowIntensity", glowIntensity);
            material.SetInt("_ShiftingToPast", shiftingToPast ? 1 : 0);
            material.SetFloat("_ShiftEdgeWidth", edgeWidth);
        });
    }

    public void ResetEffect()
    {
        currentRadius = startRadius;
        ShiftManager.ForceUpdateMaterials();
    }
    void OnDisable() 
    { 
        ResetEffect();
        toggleAction.Disable();
    }
}
