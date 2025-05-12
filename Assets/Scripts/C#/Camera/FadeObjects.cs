using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class FadeObjects : MonoBehaviour
{
    [SerializeField] private Transform player;
    private Camera cam;

    private List<Material> currentFadedMats = new List<Material>();
    static public List<Renderer> fadedRenderers = new List<Renderer>();

    private const int OPAQUE_QUEUE = 3000;
    private const int TRANSPARENT_BASE_QUEUE = 3100;

    private void Awake()
    {
        cam = gameObject.GetComponent<Camera>();
    }

    void FixedUpdate()
    {
        Vector3 camPos = cam.transform.position;
        Vector3 toPlayer = camPos - player.position;
        float dist = toPlayer.magnitude;

        var hitEntries = Physics.RaycastAll(player.position, toPlayer.normalized, dist)
            .Select(h => {
                Renderer r = h.collider.GetComponent<Renderer>();
                return new { rend = r, dist = dist - h.distance };
            })
            .Where(x => x.rend != null)
            .ToList();

        foreach (Renderer extraR in fadedRenderers)
        {
            if (!hitEntries.Any(e => e.rend == extraR))
            {
                float d = Vector3.Distance(camPos, extraR.transform.position);
                hitEntries.Add(new { rend = extraR, dist = d });
            }
        }

        var sorted = hitEntries
            .OrderByDescending(x => x.dist)
            .ToList();

        for (int i = 0; i < sorted.Count; i++)
        {
            Renderer rend = sorted[i].rend;
            Material mat = rend.material;
            if (!currentFadedMats.Contains(mat))
                currentFadedMats.Add(mat);

            mat.SetFloat("_CustomAlphaValue", 0.4f);
            mat.SetInt("_HideOutline", 1);
            mat.renderQueue = TRANSPARENT_BASE_QUEUE + i;
        }

        var toRestore = currentFadedMats
            .Where(mat => !sorted.Any(e => e.rend.material == mat))
            .ToList();

        foreach (Material mat in toRestore)
        {
            mat.SetFloat("_CustomAlphaValue", 1.0f);
            mat.SetInt("_HideOutline", 0);
            mat.renderQueue = OPAQUE_QUEUE;
            currentFadedMats.Remove(mat);
        }
    }

    public static void AddTransarentMaterial(Renderer renderer)
    {
        if (renderer != null && !fadedRenderers.Contains(renderer))
        {
            renderer.material.SetInt("_HideOutline", 1);
            fadedRenderers.Add(renderer);
        }
    }

    public static void RemoveTransarentMaterial(Renderer renderer)
    {
        if (renderer != null && fadedRenderers.Contains(renderer))
        {
            if (renderer.gameObject.CompareTag("Glass"))
            {
                renderer.material.renderQueue = 3100;
            }
            else
            {
                renderer.material.renderQueue = OPAQUE_QUEUE;
            }
            renderer.material.SetFloat("_CustomAlphaValue", 1.0f);
            renderer.material.SetInt("_HideOutline", 0);
            fadedRenderers.Remove(renderer);
        }

    }
}