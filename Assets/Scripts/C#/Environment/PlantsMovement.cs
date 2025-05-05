using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantsMovement : MonoBehaviour // Script for plant/flower movement, interaction with player
{
    [SerializeField] private float shakeAmount = 0.1f; 
    [SerializeField] private float shakeDuration = 0.8f;
    [SerializeField] private float shakeSpeed = 3f;
    [SerializeField] private float returnSpeed = 2f;
    [SerializeField] private AudioSource foliageAudio; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Flower"))
        {
            StartCoroutine(ShakeFlower(other.transform));

            if (!foliageAudio.isPlaying)
            {
            foliageAudio.Play();
            }
        }

         if (other.CompareTag("FoliageParticles"))
        {
            ParticleSystem ps = other.GetComponent<ParticleSystem>();
            ps.Play();
        }
    }

    private IEnumerator ShakeFlower(Transform flowerTransform)
    {

       Vector3 originalPosition = flowerTransform.localPosition;

       int randomAxis = Random.Range(0, 3);

       float elapsedTime = 0f;

        while (elapsedTime < shakeDuration)
        {
           float shakeOffsetX = 0f;
           float shakeOffsetZ = 0f;

            if (randomAxis == 0 || randomAxis == 2) 
            {
                shakeOffsetX = Mathf.Sin(elapsedTime * shakeSpeed) * shakeAmount;
            }
            if (randomAxis == 1 || randomAxis == 2) 
            {
                shakeOffsetZ = Mathf.Sin(elapsedTime * shakeSpeed) * shakeAmount;
            }

            flowerTransform.localPosition = new Vector3(
                originalPosition.x + shakeOffsetX,
                originalPosition.y,
                originalPosition.z + shakeOffsetZ
            );

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        float returnElapsedTime = 0f;
        Vector3 startPosition = flowerTransform.localPosition;
        
        while (returnElapsedTime < 1f) 
        {
            flowerTransform.localPosition = Vector3.Lerp(startPosition, originalPosition, returnElapsedTime);
            returnElapsedTime += Time.deltaTime * returnSpeed;
            yield return null;
        }

        flowerTransform.localPosition = originalPosition;
    }
}
