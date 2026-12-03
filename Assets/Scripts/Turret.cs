using UnityEngine;

public class Turret : MonoBehaviour
{
    public GameObject bulletPrefab;
    public GameObject blastEffectPrefab;
    public float fireDelay = 0.5f;
    public float blastCooldown = 15f;
    public float blastRadius = 4f;

    float nextFireTime;
    float blastReadyTime;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        blastReadyTime = 0f; // способность готова с начала игры
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.IsGameOver) return;
        if (Time.timeScale == 0f) return;   // на паузе не стреляем

        // 1. Поворот к курсору
        Vector3 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0f;
        Vector2 dir = mouse - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // 2. Выстрел по клику (с паузой)
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireDelay;
            Vector3 spawnPos = transform.position + transform.right * 0.7f;
            Instantiate(bulletPrefab, spawnPos, transform.rotation);
            AudioManager.Shoot();
        }

        // 3. Взрывная волна на SPACE
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= blastReadyTime)
        {
            Blast();
            blastReadyTime = Time.time + blastCooldown;
        }

        // 4. Полоска перезарядки
        float remaining = Mathf.Max(0f, blastReadyTime - Time.time);
        gm.SetBlast(1f - remaining / blastCooldown);
    }

    void Blast()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, blastRadius);
        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null) enemy.Die();
        }

        AudioManager.Blast();
        CameraShake.Shake(0.35f, 0.4f);

        if (blastEffectPrefab != null)
        {
            GameObject fx = Instantiate(blastEffectPrefab, transform.position, Quaternion.identity);
            BlastEffect be = fx.GetComponent<BlastEffect>();
            if (be != null) be.maxScale = blastRadius * 2f;
        }
    }
}