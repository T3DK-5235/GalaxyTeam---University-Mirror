using UnityEngine;

public class ShiftObjectSpawner : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool visibleInPresent = true;
    [SerializeField] private bool visibleInPast = true;

    private Material material;
    private Collider objectCollider;
    private Transform objectTransform;

    private void Awake()
    {
        // Pull objects material
        material = GetComponent<Renderer>().material;

        // Pulls objects transform
        objectTransform = GetComponent<Transform>();

        // Grab objects collider
        objectCollider = GetComponent<Collider>();

        // Register this material to the ShiftManager
        ShiftManager.Register(material);

        // Update material
        material.SetInt("_ObjectVisibileInCurrent", visibleInPresent ? 1 : 0);
        material.SetInt("_ObjectVisibileInPast", visibleInPast ? 1 : 0);
    }

    private void FixedUpdate()
    {
        if (objectCollider == null || objectTransform == null) return;

        bool isInsideAnyController = false;
        foreach (TimeShiftController controller in ShiftManager.ShiftControllers)
        {
            if (controller == null) continue;

            if (IsColliderFullyInsideSphere(objectCollider, controller.centerPoint.position, controller.currentRadius))
            {
                isInsideAnyController = true;
                break;
            }
        }

        objectCollider.enabled = isInsideAnyController ? visibleInPast : visibleInPresent;
        material.renderQueue = isInsideAnyController ? (visibleInPast ? 3000 : 3100) : (visibleInPresent ? 3000 : 3100);
    }

    bool IsColliderFullyInsideSphere(Collider _collider, Vector3 _shiftCenter, float _shiftRadius)
    {
        // Spherical collider
        if (_collider is SphereCollider sc)
        {
            Vector3 worldC = sc.transform.TransformPoint(sc.center);
            float worldR = sc.radius * MaxScale(sc.transform.lossyScale);
            return Vector3.Distance(worldC, _shiftCenter) + worldR <= _shiftRadius;
        }

        // Box collider
        if (_collider is BoxCollider bc)
        {
            Vector3 halfSize = bc.size * 0.5f;
            Vector3[] localCorners = new Vector3[8]
            {
                    new Vector3(-halfSize.x, -halfSize.y, -halfSize.z),
                    new Vector3(-halfSize.x, -halfSize.y,  halfSize.z),
                    new Vector3(-halfSize.x,  halfSize.y, -halfSize.z),
                    new Vector3(-halfSize.x,  halfSize.y,  halfSize.z),
                    new Vector3( halfSize.x, -halfSize.y, -halfSize.z),
                    new Vector3( halfSize.x, -halfSize.y,  halfSize.z),
                    new Vector3( halfSize.x,  halfSize.y, -halfSize.z),
                    new Vector3( halfSize.x,  halfSize.y,  halfSize.z),
            };

            foreach (var localCorner in localCorners)
            {
                Vector3 worldCorner = bc.transform.TransformPoint(bc.center + localCorner);
                if (Vector3.Distance(worldCorner, _shiftCenter) > _shiftRadius)
                    return false;
            }
            return true;
        }

        // Mesh collider
        if (_collider is MeshCollider mc && mc.sharedMesh != null)
        {
            foreach (var vertex in mc.sharedMesh.vertices)
            {
                Vector3 worldV = mc.transform.TransformPoint(vertex);
                if (Vector3.Distance(worldV, _shiftCenter) > _shiftRadius)
                    return false;
            }
            return true;
        }

        // 4) Fallback: AABB
        Bounds b = _collider.bounds;

        // Farthest possible point = center + half‐diagonal
        return Vector3.Distance(b.center, _shiftCenter) + b.extents.magnitude <= _shiftRadius;
    }

    private float MaxScale(Vector3 _scale)
    {
        return Mathf.Max(_scale.x, Mathf.Max(_scale.y, _scale.z));
    }
}