
using UnityEngine;
using UnityEngine.Audio;

public class AudioMixerManager : MonoBehaviour
{
    public static AudioMixerManager Instance { get; private set; }

    [SerializeField] private AudioMixer _AudioMixer;

    private const string MusicKey = "MusicVolumeKey";
    private const string SFXKey = "SFXVolumeKey";

    private const string MusicParameter = "MusicVolume";
    private const string SFXParameter = "SFXVolume";

    public float _MusicVolume { get; private set; } = 1f;
    public float _SFXVolume { get; private set; } = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadAudioVolumeValue();
    }
    void Start()
    {
        ApplyAudioSettings();
        
    }

    private void LoadAudioVolumeValue()
    {
        _MusicVolume = PlayerPrefs.GetFloat(MusicKey, 1f);
        _SFXVolume = PlayerPrefs.GetFloat(SFXKey, 1f);
    }

    private void ApplyAudioSettings()
    {
        SetAudioVolume(_MusicVolume);
        SetSFXVolume(_SFXVolume);
    }

    public void SetAudioVolume(float value)
    {
        _MusicVolume = Mathf.Clamp01(value);

        _AudioMixer.SetFloat(
            MusicParameter,
            ConvertToDecibels(_MusicVolume));

        PlayerPrefs.SetFloat(MusicKey, _MusicVolume);
    }

    public void SetSFXVolume(float value)
    {
        _SFXVolume = Mathf.Clamp01(value);

        _AudioMixer.SetFloat(
            SFXParameter,
            ConvertToDecibels(_SFXVolume));

        PlayerPrefs.SetFloat(SFXKey, _SFXVolume);
    }

    private float ConvertToDecibels(float value)
    {
        if (value <= 0.0001f)
            return -80f;

        return Mathf.Log10(value) * 20f;
    }
}
