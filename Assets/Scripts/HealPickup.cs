using UnityEngine;

public class HealPickup : MonoBehaviour
{
    public float lifetime = 8f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Collect()
    {
        GameManager.Instance.Heal();
        Destroy(gameObject);
    }
}