using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using System.Collections;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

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
        SetupUIControls();
        ApplyAllAudioSettings();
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

    private void SetupUIControls()
    {
        soundToggle = FindSceneComponent<Toggle>("Sound Toggle");

        volumeSlider = FindSceneComponent<Slider>("Master Volume slider");

        backgroundSlider = FindSceneComponent<Slider>("Background slider");

        sfxSlider = FindSceneComponent<Slider>("SFX slider");

        gameplaySlider = FindSceneComponent<Slider>("Gameplay slider");

        if (soundToggle != null)
        {
            soundToggle.SetIsOnWithoutNotify(isSoundEnabled);

            soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);
            soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
        }

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(masterVolume);

            volumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            volumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        }

        if (backgroundSlider != null)
        {
            backgroundSlider.SetValueWithoutNotify(backgroundVolume);

            backgroundSlider.onValueChanged.RemoveListener(OnBackgroundVolumeChanged);
            backgroundSlider.onValueChanged.AddListener(OnBackgroundVolumeChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfxVolume);

            sfxSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
            sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        }

        if (gameplaySlider != null)
        {
            gameplaySlider.SetValueWithoutNotify(gameplayVolume);

            gameplaySlider.onValueChanged.RemoveListener(OnGameplayVolumeChanged);
            gameplaySlider.onValueChanged.AddListener(OnGameplayVolumeChanged);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(RebindUIControls());
    }

    private IEnumerator RebindUIControls()
    {
        yield return null;

        SetupUIControls();
    }

    private T FindSceneComponent<T>(string objectName)
    where T : Component
    {
        T[] components = Resources.FindObjectsOfTypeAll<T>();

        foreach (T component in components)
        {
            if (component == null) continue;

            if (component.gameObject.name == objectName && component.gameObject.scene.IsValid() && component.gameObject.scene.isLoaded)
            {
                return component;
            }
        }
        return null;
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
