using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Transform transform;
    [SerializeField] private Transform CameraTransform;

    private void Awake()
    {
        transform = GetComponent<Transform>();
    }

    private void Update()
    {
        transform.LookAt(CameraTransform.position);
    }
}
