using UnityEngine;
using UnityEngine.UI;

public class SoundToggleUI : MonoBehaviour
{
    [Header("Music Toggle")]
    public Button musicToggleButton;
    public Image musicButtonImage;
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;

    [Header("SFX Toggle")]
    public Button sfxToggleButton;
    public Image sfxButtonImage;
    public Sprite sfxOnSprite;
    public Sprite sfxOffSprite;

    [Header("Optional: Volume Sliders")]
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;

    private AudioManager audioManager;

    void Start()
    {
        // Find the AudioManager instance
        audioManager = FindObjectOfType<AudioManager>();

        if (audioManager == null)
        {
            Debug.LogError("AudioManager not found! Make sure AudioManager is in the scene.");
            return;
        }

        // Setup button listeners
        if (musicToggleButton != null)
        {
            musicToggleButton.onClick.AddListener(ToggleMusic);
        }

        if (sfxToggleButton != null)
        {
            sfxToggleButton.onClick.AddListener(ToggleSFX);
        }

        // Setup slider listeners
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        // Initialize UI to match current audio settings
        UpdateUI();
    }

    public void ToggleMusic()
    {
        if (audioManager != null)
        {
            audioManager.ToggleMusic();
            UpdateMusicButton();

            // Play button click sound
            audioManager.PlayButtonClick();
        }
    }

    public void ToggleSFX()
    {
        if (audioManager != null)
        {
            audioManager.ToggleSFX();
            UpdateSFXButton();

            // Play button click sound (if SFX is still enabled)
            audioManager.PlayButtonClick();
        }
    }

    public void SetMusicVolume(float volume)
    {
        if (audioManager != null)
        {
            audioManager.SetMusicVolume(volume);
        }
    }

    public void SetSFXVolume(float volume)
    {
        if (audioManager != null)
        {
            audioManager.SetSFXVolume(volume);
        }
    }

    private void UpdateUI()
    {
        UpdateMusicButton();
        UpdateSFXButton();
        UpdateVolumeSliders();
    }

    private void UpdateMusicButton()
    {
        if (musicButtonImage != null && audioManager != null)
        {
            musicButtonImage.sprite = audioManager.musicEnabled ? musicOnSprite : musicOffSprite;
        }
    }

    private void UpdateSFXButton()
    {
        if (sfxButtonImage != null && audioManager != null)
        {
            sfxButtonImage.sprite = audioManager.sfxEnabled ? sfxOnSprite : sfxOffSprite;
        }
    }

    private void UpdateVolumeSliders()
    {
        if (audioManager != null)
        {
            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.value = audioManager.musicVolume;
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = audioManager.sfxVolume;
            }
        }
    }

    // Call this method when the UI becomes active to ensure it's up to date
    void OnEnable()
    {
        if (audioManager != null)
        {
            UpdateUI();
        }
    }
}