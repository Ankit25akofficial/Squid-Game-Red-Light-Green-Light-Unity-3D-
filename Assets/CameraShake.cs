using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    Vector3 originalPos;

    void Start()
    {
        originalPos = transform.localPosition;
    }

    public IEnumerator Shake(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            // SAFE SHAKE POSITION
            Vector3 shakePos = new Vector3(
                originalPos.x + x,
                originalPos.y + y,
                originalPos.z
            );

            // NaN CHECK
            if(float.IsNaN(shakePos.x) || float.IsNaN(shakePos.y))
            {
                yield break;
            }

            transform.localPosition = shakePos;

            elapsed += Time.deltaTime;

            yield return null;
        }

        // RESET CAMERA POSITION
        transform.localPosition = originalPos;
    }
}