using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sources (можно оставить пустыми, создадутся сами)")]
    public AudioSource sfxSource;
    public AudioSource musicSource;

    [Header("Music")]
    public AudioClip musicClip;
    [Range(0f, 1f)] public float musicVolume = 0.4f;

    [Header("Sound effects")]
    [Range(0f, 1f)] public float sfxVolume = 1f;
    public AudioClip shootClip;
    public AudioClip hitClip;
    public AudioClip enemyDieClip;
    public AudioClip loseLifeClip;
    public AudioClip blastClip;
    public AudioClip healClip;
    public AudioClip waveStartClip;
    public AudioClip gameOverClip;
    public AudioClip winClip;
    public AudioClip clickClip;

    void Awake()
    {
        Instance = this;

        // Источник для эффектов
        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.mute = false;
        sfxSource.spatialBlend = 0f;

        // Источник для музыки
        if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.spatialBlend = 0f;

        if (musicClip != null)
        {
            musicSource.clip = musicClip;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
    }

    void Play(AudioClip clip, float volume)
    {
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: клип не назначен в Inspector");
            return;
        }
        sfxSource.PlayOneShot(clip, volume * sfxVolume);
    }

    public static void Shoot()     { if (Instance) Instance.Play(Instance.shootClip, 0.5f); }
    public static void Hit()       { if (Instance) Instance.Play(Instance.hitClip, 0.7f); }
    public static void EnemyDie()  { if (Instance) Instance.Play(Instance.enemyDieClip, 0.7f); }
    public static void LoseLife()  { if (Instance) Instance.Play(Instance.loseLifeClip, 1f); }
    public static void Blast()     { if (Instance) Instance.Play(Instance.blastClip, 1f); }
    public static void Heal()      { if (Instance) Instance.Play(Instance.healClip, 1f); }
    public static void WaveStart() { if (Instance) Instance.Play(Instance.waveStartClip, 1f); }
    public static void GameOver()  { if (Instance) Instance.Play(Instance.gameOverClip, 1f); }
    public static void Win()       { if (Instance) Instance.Play(Instance.winClip, 1f); }
    public static void Click()     { if (Instance) Instance.Play(Instance.clickClip, 0.8f); }
}