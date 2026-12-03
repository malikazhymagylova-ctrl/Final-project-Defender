using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DamageFlash : MonoBehaviour
{
    public static DamageFlash Instance { get; private set; }

    public Image flashImage;
    [Range(0f, 1f)] public float maxAlpha = 0.35f;   // насколько красным станет экран
    public float duration = 0.35f;                   // как быстро гаснет

    Coroutine routine;

    void Awake()
    {
        Instance = this;
        if (flashImage == null) flashImage = GetComponent<Image>();
        SetAlpha(0f);
    }

    public static void Flash()
    {
        if (Instance != null) Instance.StartFlash();
    }

    void StartFlash()
    {
        if (flashImage == null) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(DoFlash());
    }

    IEnumerator DoFlash()
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            SetAlpha(maxAlpha * (1f - t / duration));
            yield return null;
        }
        SetAlpha(0f);
        routine = null;
    }

    void SetAlpha(float a)
    {
        Color c = flashImage.color;
        c.a = a;
        flashImage.color = c;
    }
}