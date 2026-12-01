using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SoundSettingsMenuUI : MonoBehaviour
{
    [Header("Music UI Settings")]
    [SerializeField] private Slider _MusicValueSlider;
    [SerializeField] private TextMeshProUGUI _MusicValueText;

    [Header("SFX UI Settings")]
    [SerializeField] private Slider _SFXValueSlider;
    [SerializeField] private TextMeshProUGUI _SFXValueText;

    private void OnEnable()
    {
        AudioMixerManager audio = AudioMixerManager.Instance;
        if (audio == null) return;

        // Event tetiklemeden slider'ları kayıtlı değerlere çek
        _MusicValueSlider.SetValueWithoutNotify(audio._MusicVolume);
        _SFXValueSlider.SetValueWithoutNotify(audio._SFXVolume);
        UpdateMusicValueText(audio._MusicVolume);
        UpdateSFXValueText(audio._SFXVolume);

        _MusicValueSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        _SFXValueSlider.onValueChanged.AddListener(OnSFXSliderChanged);
    }

    private void OnDisable()
    {
        _MusicValueSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);
        _SFXValueSlider.onValueChanged.RemoveListener(OnSFXSliderChanged);
    }

    private void OnMusicSliderChanged(float value)
    {
        AudioMixerManager.Instance.SetAudioVolume(value);
        UpdateMusicValueText(value);
    }

    private void OnSFXSliderChanged(float value)
    {
        AudioMixerManager.Instance.SetSFXVolume(value);
        UpdateSFXValueText(value);
    }

    private void UpdateMusicValueText(float value) =>
        _MusicValueText.text = Mathf.RoundToInt(value * 100f).ToString();

    private void UpdateSFXValueText(float value) =>
        _SFXValueText.text = Mathf.RoundToInt(value * 100f).ToString();
}