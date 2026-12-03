using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static int Alive; // сколько врагов сейчас на поле

    public float speed = 1.5f;
    public int health = 1;
    public int scoreValue = 10;
    public float reachDistance = 0.8f;   // на каком расстоянии от центра враг "дошёл"
    [Range(0f, 1f)] public float dropChance = 0.15f;
    public GameObject healPrefab;
    public GameObject deathEffect;       // частицы при смерти (необязательно)
    public Color damagedColor = Color.white;

    SpriteRenderer sr;
    Color baseColor = Color.white;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) baseColor = sr.color;
        Alive++;
    }

    void OnDestroy()
    {
        Alive = Mathf.Max(0, Alive - 1);
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.IsGameOver) return;

        transform.position = Vector3.MoveTowards(transform.position, Vector3.zero, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, Vector2.zero) <= reachDistance)
        {
            SpawnEffect();
            gm.LoseLife();
            Destroy(gameObject);
        }
    }

    public void TakeHit()
    {
        health--;
        if (health <= 0)
        {
            Die();
        }
        else
        {
            AudioManager.Hit();
            if (sr != null) sr.color = damagedColor; // цвет светлеет после первого попадания
        }
    }

    public void Die()
    {
        GameManager.Instance.AddScore(scoreValue);
        AudioManager.EnemyDie();
        SpawnEffect();
        if (healPrefab != null && Random.value < dropChance)
            Instantiate(healPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    void SpawnEffect()
    {
        if (deathEffect == null) return;
        GameObject fx = Instantiate(deathEffect, transform.position, Quaternion.identity);
        ParticleSystem ps = fx.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ParticleSystem.MainModule main = ps.main;
            main.startColor = baseColor;
        }
    }
}