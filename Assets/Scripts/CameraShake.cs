using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    Vector3 originalPos;
    Coroutine routine;

    void Awake()
    {
        Instance = this;
        originalPos = transform.localPosition;
    }

    public static void Shake(float duration, float magnitude)
    {
        if (Instance != null) Instance.StartShake(duration, magnitude);
    }

    void StartShake(float duration, float magnitude)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(DoShake(duration, magnitude));
    }

    IEnumerator DoShake(float duration, float magnitude)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float falloff = 1f - t / duration;
            Vector2 offset = Random.insideUnitCircle * magnitude * falloff;
            transform.localPosition = originalPos + new Vector3(offset.x, offset.y, 0f);
            yield return null;
        }
        transform.localPosition = originalPos;
        routine = null;
    }
}