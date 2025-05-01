using UnityEngine;
using System.IO;
using UnityEngine.UI;

public class SavePoint : MonoBehaviour
{
    // Saving UI text 
 //   [SerializeField] private GameObject savingText;
  //  [SerializeField] private float fadedAlpha;
   // [SerializeField] private float currentAlpha;
  //  [SerializeField] private CanvasGroup canvasGroup;


    void Start()
    {
     //   CanvasGroup canvasGroup = savingText.GetComponent<CanvasGroup>();
     //   fadedAlpha = 0;
     //   currentAlpha = 1;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SavePoint")) // If player collides with a save point
        {
            SavePlayerData(transform);
        //    savingText.SetActive(true);

         //   TextFade();
        }
    }

  //  private void TextFade()
 //   {
      //  while (canvasGroup.alpha > fadedAlpha) { 
      //  canvasGroup.alpha = Mathf.MoveTowards(currentAlpha, fadedAlpha, 10f * Time.deltaTime);
      //  }
  //  }

    void Update()
    {
       // canvasGroup.alpha = Mathf.MoveTowards(currentAlpha, fadedAlpha, 10f * Time.deltaTime);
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