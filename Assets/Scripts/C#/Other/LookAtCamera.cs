using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Transform transform;

    private void Awake()
    {
        transform = GetComponent<Transform>();
    }

    private void Update()
    {
        transform.LookAt(Camera.main.transform.position);
    }
}
