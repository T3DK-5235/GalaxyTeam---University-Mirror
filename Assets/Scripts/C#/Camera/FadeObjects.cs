using UnityEngine;
using System.Collections.Generic;

public class FadeObjects : MonoBehaviour
{
    [SerializeField] private Transform player;
    private Camera cam;

    private List<Material> currentFadedMats = new List<Material>();

    private void Awake()
    {
        cam = gameObject.GetComponent<Camera>();
    }

    void FixedUpdate()
    {
        Vector3 camPos = cam.transform.position;
        Vector3 toPlayer = player.position - camPos;
        float dist = toPlayer.magnitude;

        RaycastHit[] hits = Physics.RaycastAll(camPos, toPlayer.normalized, dist);

        List<Material> blockedMats = new List<Material>();
        foreach (var hit in hits)
        {
            var rend = hit.collider.GetComponent<Renderer>();
            if (rend != null)
            {
                Material material = rend.material;
                blockedMats.Add(material);
                if (!currentFadedMats.Contains(material))
                    currentFadedMats.Add(material);
            }
        }

        foreach (Material mat in blockedMats)
        {
            mat.SetFloat("_CustomAlphaValue", 0.7f);
            mat.renderQueue = 3100;
        }
        List<Material> removedMats = new List<Material>();
        foreach (Material mat in currentFadedMats)
        {
            if (blockedMats.Contains(mat))
                continue;
           
            mat.SetFloat("_CustomAlphaValue", 1.0f);
            mat.renderQueue =  3000;
            removedMats.Add(mat);
        }
        foreach (Material mat in removedMats)
        {
            currentFadedMats.Remove(mat);
        }
    }
}
