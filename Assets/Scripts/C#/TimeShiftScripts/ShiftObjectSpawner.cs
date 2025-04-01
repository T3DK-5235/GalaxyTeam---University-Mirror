using UnityEngine;

public class ShiftObjectSpawner : MonoBehaviour
{
    //[HideInInspector] public Material material;
    [SerializeField] public Material material;

    [Space]
    [Header("Shader Effect Settings")]
    [SerializeField] float effectSpeed = 1.0f;

    [Space]
    [Header("Shader Effect Stats")]
    [Range(0.0f, 1.0f)]
    [SerializeField] float currentProgress;
    private E_State currentState;

    private void Awake()
    {
        currentProgress = 0.0f;
        currentState = E_State.Idle;
        material.renderQueue = 3100;
    }

    private void Update()
    {
        if (material == null)
        {
            Debug.Log("PLEASE ASSIGN MATERIAL WHEN USING ShiftObjectSpawner.cs");
            return;
        }
        if (currentState == E_State.Idle)
        {
            return;
        }
         
        if (currentState == E_State.Spawning)
        {
            // 1.0f == 100% progress 
            currentProgress += currentProgress < 1.0f ? effectSpeed * Time.deltaTime : 0;
        }
        else if (currentState == E_State.Removing)
        {
            // 0.0f == 0% progress
            currentProgress -= currentProgress > 0.0f ? effectSpeed * Time.deltaTime : 0;
        }

        material.SetFloat("_ShiftObjectVisibility", currentProgress);
    }

    public void spawnObject()
    {
        currentState = E_State.Spawning;
    }

    public void removeObject()
    {
        currentState = E_State.Removing;
    }

    enum E_State
    { 
        Spawning,
        Removing,
        Idle
    }
}