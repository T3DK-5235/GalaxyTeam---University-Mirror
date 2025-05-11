using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Transform transform;
    private Transform cameraTransform;

    private void Awake()
    {
        transform = GetComponent<Transform>();
        cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        transform.LookAt(cameraTransform.position);
    }
}
