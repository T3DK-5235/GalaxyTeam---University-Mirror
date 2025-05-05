using UnityEngine;
using System.IO;
using UnityEngine.UI;

public class SavePoint : MonoBehaviour
{
   [SerializeField] private CanvasGroup savingTextCanvasGroup;
   [SerializeField] private float fadeDuration = 2f;
    private bool isFading = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SavePoint")) 
        {
            SavePlayerData(transform);
            ShowSavingText();
        }
    }

    private void ShowSavingText()
    {
        if (!isFading)
        {
            savingTextCanvasGroup.gameObject.SetActive(true);
            savingTextCanvasGroup.alpha = 1f;
            StartCoroutine(FadeOutText());
        }
    }

    private System.Collections.IEnumerator FadeOutText()
    {
        isFading = true;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            savingTextCanvasGroup.alpha = alpha;
            yield return null;
        }

        savingTextCanvasGroup.alpha = 0f;
        savingTextCanvasGroup.gameObject.SetActive(false);
        isFading = false;
    }

    public void SavePlayerData(Transform playerTransform)
    {
        PlayerSaveData saveData = new PlayerSaveData // creating new PlayerSaveData object
        {
            // saving the player's position and rotation
            posX = playerTransform.position.x,
            posY = playerTransform.position.y,
            posZ = playerTransform.position.z,
            rotX = playerTransform.rotation.x,
            rotY = playerTransform.rotation.y,
            rotZ = playerTransform.rotation.z,
            rotW = playerTransform.rotation.w
        };


        string json = JsonUtility.ToJson(saveData);
        SaveToFile(json);
    }

    private void SaveToFile(string json)
    {
        string filePath = Application.persistentDataPath + "/playerSaveData.json";

        try
        {
            File.WriteAllText(filePath, json); // writing the save data to the JSON file
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error saving player data: " + e.Message);
        }
    }
}