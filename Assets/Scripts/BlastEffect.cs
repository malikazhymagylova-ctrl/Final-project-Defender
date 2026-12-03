using UnityEngine;

public class BlastEffect : MonoBehaviour
{
    public float duration = 0.35f;
    public float maxScale = 8f;

    SpriteRenderer sr;
    float t;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = t / duration;
        transform.localScale = Vector3.one * Mathf.Lerp(0.5f, maxScale, k);
        Color c = sr.color;
        c.a = 1f - k;
        sr.color = c;
        if (k >= 1f) Destroy(gameObject);
    }
}