using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using System.Collections;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private HomeUIReferences currentUI;
    private bool isInitialized = false;

    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    public AudioMixerGroup sfxGroup;
    public AudioMixerGroup gameplayGroup;

    [Header("Exposed Parameter Names")]
    public string masterParameter = "MasterVolume";
    public string backgroundParameter = "BackgroundVolume";
    public string sfxParameter = "SFXVolume";
    public string gameplayParameter = "GameplayVolume";

    [Header("Audio Sources")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource gameplayAudioSource;
 [Header("UI Controls")]
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Slider backgroundSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider gameplaySlider;
    [SerializeField] private Slider volumeSlider;

   
    [Header("Default Values")]
    [Range(0f, 1f)]
    [SerializeField] private float defaultMasterVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float defaultBackgroundVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float defaultSFXVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float defaultGameplayVolume = 0.8f;

    [SerializeField] private bool defaultSoundEnabled = true;

    [Header("UI Sound Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float defaultHoverScale = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] private float defaultClickScale = 0.7f;

    private bool isSoundEnabled = true;

    private float backgroundVolume;
    private float sfxVolume;
    private float gameplayVolume;
    private float masterVolume;

    private float hoverScale;
    private float clickScale;

    private const float minDecibels = -80f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializeAudio();
        SetupAudioSources();

        isInitialized = true;

        ApplyAllAudioSettings();

        if (currentUI != null)
        {
            SetupUIControls(currentUI);
        }
    }

    public void SetLevelUI(LevelUIReferences ui)
    {
        if (ui == null) return;

        if (soundToggle != null) soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);

        if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);

        if (backgroundSlider != null) backgroundSlider.onValueChanged.RemoveListener(OnBackgroundVolumeChanged);

        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);

        if (gameplaySlider != null) gameplaySlider.onValueChanged.RemoveListener(OnGameplayVolumeChanged);

        soundToggle = ui.soundToggle;
        volumeSlider = ui.masterVolumeSlider;
        backgroundSlider = ui.backgroundSlider;
        sfxSlider = ui.sfxSlider;
        gameplaySlider = ui.gameplaySlider;

        if (soundToggle != null)
        {
            soundToggle.SetIsOnWithoutNotify(isSoundEnabled);
            soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
        }

        // Master Volume
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(masterVolume);
            volumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        }

        // Background
        if (backgroundSlider != null)
        {
            backgroundSlider.SetValueWithoutNotify(backgroundVolume);
            backgroundSlider.onValueChanged.AddListener(OnBackgroundVolumeChanged);
        }

        // SFX
        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfxVolume);
            sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        }

        // Gameplay
        if (gameplaySlider != null)
        {
            gameplaySlider.SetValueWithoutNotify(gameplayVolume);
            gameplaySlider.onValueChanged.AddListener(OnGameplayVolumeChanged);
        }
    }

    private void InitializeAudio()
    {
        isSoundEnabled = PlayerPrefs.GetInt("SoundEnabled", defaultSoundEnabled ? 1 : 0) == 1;

        masterVolume = PlayerPrefs.GetFloat("MasterVolume", defaultMasterVolume);

        backgroundVolume = PlayerPrefs.GetFloat("BackgroundVolume", defaultBackgroundVolume);

        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", defaultSFXVolume);

        gameplayVolume = PlayerPrefs.GetFloat("GameplayVolume", defaultGameplayVolume);

        hoverScale = PlayerPrefs.GetFloat("HoverScale", defaultHoverScale);

        clickScale = PlayerPrefs.GetFloat("ClickScale", defaultClickScale);
    }

    private void SetupAudioSources()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;

        if (sfxGroup != null)
        {
            audioSource.outputAudioMixerGroup = sfxGroup;
        }

        if (gameplayAudioSource == null || gameplayAudioSource == audioSource)
        {
            gameplayAudioSource = gameObject.AddComponent<AudioSource>();
        }

        gameplayAudioSource.playOnAwake = false;
        gameplayAudioSource.loop = false;

        if (gameplayGroup != null)
        {
            gameplayAudioSource.outputAudioMixerGroup = gameplayGroup;
        }
    }

    public void SetUI(HomeUIReferences references)
    {
        if (references == null) return;

        currentUI = references;

        if (isInitialized)
        {
            SetupUIControls(references);
        }
    }

    private void SetupUIControls(HomeUIReferences references)
    {
        if (soundToggle != null)
            soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);

        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);

        if (backgroundSlider != null)
            backgroundSlider.onValueChanged.RemoveListener(OnBackgroundVolumeChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);

        if (gameplaySlider != null)
            gameplaySlider.onValueChanged.RemoveListener(OnGameplayVolumeChanged);

        soundToggle = references.soundToggle;
        volumeSlider = references.masterVolumeSlider;
        backgroundSlider = references.backgroundSlider;
        sfxSlider = references.sfxSlider;
        gameplaySlider = references.gameplaySlider;

        // Toggle
        if (soundToggle != null)
        {
            soundToggle.SetIsOnWithoutNotify(isSoundEnabled);
            soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
        }

        // Master
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(masterVolume);
            volumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        }

        // Background
        if (backgroundSlider != null)
        {
            backgroundSlider.SetValueWithoutNotify(backgroundVolume);
            backgroundSlider.onValueChanged.AddListener(OnBackgroundVolumeChanged);
        }

        // SFX
        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfxVolume);
            sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        }

        // Gameplay
        if (gameplaySlider != null)
        {
            gameplaySlider.SetValueWithoutNotify(gameplayVolume);
            gameplaySlider.onValueChanged.AddListener(OnGameplayVolumeChanged);
        }
    }

    private float VolumeToDecibels(float volume)
    {
        if (volume <= 0.0001f)
            return minDecibels;

        return Mathf.Max(minDecibels, 20f * Mathf.Log10(volume));
    }

    private void SetMixerVolume(string parameter, float volume)
    {
        if (audioMixer == null)
        {
            return;
        }

        bool success = audioMixer.SetFloat(parameter, VolumeToDecibels(volume));
    }

    private void ApplyAllAudioSettings()
    {
        ApplyMasterVolume();

        SetMixerVolume(backgroundParameter, backgroundVolume);
        SetMixerVolume(sfxParameter, sfxVolume);
        SetMixerVolume(gameplayParameter, gameplayVolume);
    }

    public void OnSoundToggleChanged(bool isEnabled)
    {
        isSoundEnabled = isEnabled;

        PlayerPrefs.SetInt("SoundEnabled", isEnabled ? 1 : 0);
        PlayerPrefs.Save();

        ApplyMasterVolume();
    }

    public void SetSoundEnabled(bool enabled)
    {
        if (soundToggle != null)
        {
            soundToggle.SetIsOnWithoutNotify(enabled);
        }

        OnSoundToggleChanged(enabled);
    }

    public bool IsSoundEnabled()
    {
        return isSoundEnabled;
    }

    public void OnBackgroundVolumeChanged(float volume)
    {
        backgroundVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat("BackgroundVolume", backgroundVolume);

        PlayerPrefs.Save();

        SetMixerVolume(backgroundParameter, backgroundVolume);
    }

    public void OnSFXVolumeChanged(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.Save();

        SetMixerVolume(sfxParameter, sfxVolume);
    }

    public void OnGameplayVolumeChanged(float volume)
    {
        gameplayVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat("GameplayVolume", gameplayVolume);

        PlayerPrefs.Save();

        SetMixerVolume(gameplayParameter, gameplayVolume);
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (audioSource != null && clip != null && isSoundEnabled)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }

    public void PlayGameplaySound(AudioClip clip, float volume = 1f)
    {
        if (gameplayAudioSource != null && clip != null && isSoundEnabled)
        {
            gameplayAudioSource.PlayOneShot(clip, volume);
        }
    }

    // Hover
    public void PlayHoverSound(AudioClip clip)
    {
        if (audioSource != null &&
            clip != null &&
            isSoundEnabled)
        {
            audioSource.PlayOneShot(
                clip,
                hoverScale
            );
        }
    }

    // Click
    public void PlayClickSound(AudioClip clip)
    {
        if (audioSource != null && clip != null && isSoundEnabled)
        {
            audioSource.PlayOneShot(clip, clickScale);
        }
    }

    public void SetVolume(float volume)
    {
        OnMasterVolumeChanged(volume);

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(masterVolume);
        }
    }

    public float GetCurrentVolume()
    {
        return masterVolume;
    }

    public void SetHoverScale(float scale)
    {
        hoverScale = Mathf.Clamp01(scale);

        PlayerPrefs.SetFloat("HoverScale", hoverScale);
        PlayerPrefs.Save();
    }

    public void SetClickScale(float scale)
    {
        clickScale = Mathf.Clamp01(scale);

        PlayerPrefs.SetFloat("ClickScale", clickScale);
        PlayerPrefs.Save();
    }

    public float GetHoverScale()
    {
        return hoverScale;
    }

    public float GetClickScale()
    {
        return clickScale;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;

        if (soundToggle != null)
        {
            soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);
        }

        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
        }

        if (backgroundSlider != null)
        {
            backgroundSlider.onValueChanged.RemoveListener(OnBackgroundVolumeChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
        }

        if (gameplaySlider != null)
        {
            gameplaySlider.onValueChanged.RemoveListener(OnGameplayVolumeChanged);
        }
    }

    public void OnMasterVolumeChanged(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat("MasterVolume", masterVolume);

        PlayerPrefs.Save();

        ApplyMasterVolume();
    }

    private void ApplyMasterVolume()
    {
        if (audioMixer == null) return;

        audioMixer.SetFloat(masterParameter, isSoundEnabled ? VolumeToDecibels(masterVolume) : minDecibels);
    }
}
