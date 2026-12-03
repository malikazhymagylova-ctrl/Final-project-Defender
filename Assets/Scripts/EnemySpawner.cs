using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject fastPrefab;
    public GameObject sturdyPrefab;
    public float spawnDistance = 12f;  // за краем экрана
    public float wavePause = 3f;
    public int wavesToWin = 10;        // сколько волн нужно пройти для победы

    int wave;

    void Start()
    {
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        GameManager gm = GameManager.Instance;
        yield return new WaitForSeconds(wavePause);

        while (!gm.IsGameOver)
        {
            wave++;
            gm.SetWave(wave);

            int count = 4 + wave * 2;
            float speedMult = 1f + 0.1f * (wave - 1);
            float interval = Mathf.Max(0.3f, 1.2f - 0.08f * wave);
            float sturdyChance = Mathf.Clamp01(0.15f + 0.05f * wave);

            for (int i = 0; i < count; i++)
            {
                if (gm.IsGameOver) yield break;
                Spawn(speedMult, sturdyChance);
                yield return new WaitForSeconds(interval);
            }

            // ждём, пока все враги волны исчезнут
            while (Enemy.Alive > 0 && !gm.IsGameOver) yield return null;

            // победа после последней волны
            if (!gm.IsGameOver && wave >= wavesToWin)
            {
                gm.Win();
                yield break;
            }

            yield return new WaitForSeconds(wavePause);
        }
    }

    void Spawn(float speedMult, float sturdyChance)
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector3 pos = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * spawnDistance;
        GameObject prefab = Random.value < sturdyChance ? sturdyPrefab : fastPrefab;
        GameObject go = Instantiate(prefab, pos, Quaternion.identity);
        go.GetComponent<Enemy>().speed *= speedMult;
    }
}