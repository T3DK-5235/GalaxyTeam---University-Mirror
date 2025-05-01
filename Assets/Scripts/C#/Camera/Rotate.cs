using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Rotate : MonoBehaviour
{
    [SerializeField] private float rotateSpeed;
    [SerializeField] private PlayerInputActions inputActions;
    private InputAction rotateAction;
    private Vector2 rotateDirection;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        rotateAction = inputActions.Camera.Rotate;
        rotateAction.Enable();
    }

    private void OnDisable()
    {
        rotateAction.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        rotateDirection = rotateAction.ReadValue<Vector2>();
        
    }
}
