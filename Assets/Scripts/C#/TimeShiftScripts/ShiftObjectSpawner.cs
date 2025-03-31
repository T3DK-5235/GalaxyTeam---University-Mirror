using UnityEngine;

public class ShiftObjectSpawner : MonoBehaviour
{
    [HideInInspector] public Material material;

    [Space]
    [Header("Shader Effect Settings")]
    [SerializeField] float effectSpeed = 1.0f;

    [Space]
    [Header("Shader Effect Stats")]
    [SerializeField] float currentProgress;
    private State currentState;

    private void Awake()
    {
        currentProgress = 0.0f;
        currentState = State.Idle;
    }

    private void Update()
    {
        if (material == null)
        {
            Debug.Log("PLEASE ASSIGN MATERIAL WHEN USING ShiftObjectSpawner.cs");
            return;
        }
        if (currentState == State.Idle)
        {
            return;
        }
         
        if (currentState == State.Spawning)
        {
            // 1.0f == 100% progress 
            currentProgress += currentProgress < 1.0f ? effectSpeed * Time.deltaTime : 0;
        }
        else if (currentState == State.Removing)
        {
            // 0.0f == 0% progress
            currentProgress -= currentProgress > 0.0f ? effectSpeed * Time.deltaTime : 0;
        }

        material.SetFloat("_ShiftObjectVisibility", currentProgress);
    }

    public void spawnObject()
    {
        currentState = State.Spawning;
    }

    public void removeObject()
    {
        currentState = State.Removing;
    }

    enum State
    { 
        Spawning,
        Removing,
        Idle
    }

}
