using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource backgroundMusicSource;
    public AudioSource sfxSource;

    [Header("Background Music")]
    public AudioClip backgroundMusic;
    public float musicVolume = 0.5f;

    [Header("Game Sound Effects")]
    public AudioClip ballJumpSound;
    public AudioClip ballCrashSound;
    public AudioClip scoreSound;
    public AudioClip achievementSound;

    [Header("UI Sound Effects")]
    public AudioClip buttonClickSound;
    public AudioClip gameOverSound;

    [Header("Volume Settings")]
    public float sfxVolume = 0.7f;
    [SerializeField] private bool _musicEnabled = true;
    [SerializeField] private bool _sfxEnabled = true;

    // Public properties to access the private fields
    public bool musicEnabled
    {
        get { return _musicEnabled; }
        set { _musicEnabled = value; }
    }

    public bool sfxEnabled
    {
        get { return _sfxEnabled; }
        set { _sfxEnabled = value; }
    }

    private static AudioManager instance;

    void Awake()
    {
        // Singleton pattern - only one AudioManager
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Load volume settings
        LoadAudioSettings();

        // Start background music
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        if (backgroundMusicSource != null && backgroundMusic != null && musicEnabled)
        {
            backgroundMusicSource.clip = backgroundMusic;
            backgroundMusicSource.volume = musicVolume;
            backgroundMusicSource.loop = true;
            backgroundMusicSource.Play();
            Debug.Log("Background music started");
        }
    }

    public void StopBackgroundMusic()
    {
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.Stop();
        }
    }

    public void PlayBallJump()
    {
        PlaySFX(ballJumpSound);
    }

    public void PlayBallCrash()
    {
        PlaySFX(ballCrashSound);
    }

    public void PlayScore()
    {
        PlaySFX(scoreSound);
    }

    public void PlayAchievement()
    {
        PlaySFX(achievementSound);
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSound);
    }

    public void PlayGameOver()
    {
        PlaySFX(gameOverSound);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null && sfxEnabled)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.volume = musicVolume;
        }
        SaveAudioSettings();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        SaveAudioSettings();
    }

    public void ToggleMusic()
    {
        musicEnabled = !musicEnabled;
        if (musicEnabled)
        {
            PlayBackgroundMusic();
        }
        else
        {
            StopBackgroundMusic();
        }
        SaveAudioSettings();
    }

    public void ToggleSFX()
    {
        sfxEnabled = !sfxEnabled;
        SaveAudioSettings();
    }

    private void SaveAudioSettings()
    {
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetInt("MusicEnabled", musicEnabled ? 1 : 0);
        PlayerPrefs.SetInt("SFXEnabled", sfxEnabled ? 1 : 0);
    }

    private void LoadAudioSettings()
    {
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.7f);
        musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        sfxEnabled = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;
    }

    // Static methods for easy access from other scripts
    public static void PlayJumpSound()
    {
        if (instance != null) instance.PlayBallJump();
    }

    public static void PlayCrashSound()
    {
        if (instance != null) instance.PlayBallCrash();
    }

    public static void PlayScoreSound()
    {
        if (instance != null) instance.PlayScore();
    }

    public static void PlayAchievementSound()
    {
        if (instance != null) instance.PlayAchievement();
    }
}