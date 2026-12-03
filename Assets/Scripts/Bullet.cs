using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;
    bool used;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime); // вдоль своей оси X
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            used = true;
            enemy.TakeHit();
            Destroy(gameObject);
            return;
        }

        HealPickup heal = other.GetComponent<HealPickup>();
        if (heal != null)
        {
            used = true;
            heal.Collect();
            Destroy(gameObject);
        }
    }
}