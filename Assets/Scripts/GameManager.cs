using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Rules")]
    public int maxLives = 3;

    [Header("UI")]
    public TMP_Text livesText;          // можно оставить пустым, если есть сердечки
    public TMP_Text scoreText;
    public TMP_Text waveText;
    public TMP_Text gameOverText;
    public GameObject gameOverPanel;
    public Slider blastSlider;

    [Header("Hearts")]
    public Image[] heartImages;         // сердечки слева направо
    public Sprite fullHeart;
    public Sprite emptyHeart;

    [Header("Wave banner")]
    public TMP_Text waveBanner;         // большая надпись WAVE N по центру
    public float bannerDuration = 2f;

    [Header("Wave background colors (необязательно, Alpha = 255)")]
    public Color[] waveColors;

    public int Lives { get; private set; }
    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }

    Coroutine bannerRoutine;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Lives = maxLives;
        Score = 0;
        IsGameOver = false;
        Enemy.Alive = 0;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (waveBanner != null) waveBanner.gameObject.SetActive(false);
        RefreshUI();
    }

    void Update()
    {
        if (IsGameOver && Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddScore(int points)
    {
        if (IsGameOver) return;
        Score += points;
        RefreshUI();
    }

    public void LoseLife()
    {
        if (IsGameOver) return;
        Lives--;
        RefreshUI();
        CameraShake.Shake(0.3f, 0.35f);
        DamageFlash.Flash();
        if (Lives <= 0) EndGame();
        else AudioManager.LoseLife();
    }

    public void Heal()
    {
        if (IsGameOver) return;
        Lives = Mathf.Min(Lives + 1, maxLives);
        RefreshUI();
        AudioManager.Heal();
    }

    public void SetWave(int wave)
    {
        if (waveText != null) waveText.text = "Wave " + wave;
        AudioManager.WaveStart();

        if (waveColors != null && waveColors.Length > 0 && Camera.main != null)
            Camera.main.backgroundColor = waveColors[(wave - 1) % waveColors.Length];

        if (waveBanner != null)
        {
            if (bannerRoutine != null) StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(ShowBanner("WAVE " + wave));
        }
    }

    IEnumerator ShowBanner(string message)
    {
        waveBanner.gameObject.SetActive(true);
        waveBanner.text = message;

        float t = 0f;
        while (t < bannerDuration)
        {
            t += Time.deltaTime;
            float k = t / bannerDuration;

            // быстро появляется, держится, плавно исчезает
            float alpha = k < 0.15f ? k / 0.15f : (k > 0.7f ? 1f - (k - 0.7f) / 0.3f : 1f);
            // в начале надпись крупнее и уменьшается до нормального размера
            float scale = Mathf.Lerp(1.5f, 1f, Mathf.Clamp01(k / 0.2f));

            Color c = waveBanner.color;
            c.a = Mathf.Clamp01(alpha);
            waveBanner.color = c;
            waveBanner.rectTransform.localScale = Vector3.one * scale;

            yield return null;
        }

        waveBanner.gameObject.SetActive(false);
    }

    public void SetBlast(float ratio)
    {
        if (blastSlider != null) blastSlider.value = Mathf.Clamp01(ratio);
    }

    void EndGame()
    {
        IsGameOver = true;
        AudioManager.GameOver();
        if (waveBanner != null) waveBanner.gameObject.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameOverText != null)
            gameOverText.text = "GAME OVER\nScore: " + Score;
    }

    public void Win()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        AudioManager.Win();
        if (waveBanner != null) waveBanner.gameObject.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameOverText != null)
            gameOverText.text = "YOU WIN!\nScore: " + Score;
    }

    void RefreshUI()
    {
        if (livesText != null) livesText.text = "Lives: " + Lives;
        if (scoreText != null) scoreText.text = "Score: " + Score;

        // сердечки: первые Lives штук полные, остальные пустые
        if (heartImages != null)
        {
            for (int i = 0; i < heartImages.Length; i++)
            {
                if (heartImages[i] == null) continue;
                heartImages[i].sprite = i < Lives ? fullHeart : emptyHeart;
            }
        }
    }
}