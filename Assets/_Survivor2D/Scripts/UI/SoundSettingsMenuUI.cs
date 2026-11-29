using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SoundSettingsMenuUI : MonoBehaviour
{
    [Header("Music UI Settings")]
    [SerializeField] Slider _MusicValueSlider;
    [SerializeField] TextMeshProUGUI _MusicValueText;

    [Header("SFX UI Settings")]
    [SerializeField] Slider _SFXValueSlider;
    [SerializeField] TextMeshProUGUI _SFXValueText;

    void Start()
    {
        _MusicValueSlider.value = AudioMixerManager.Instance._MusicVolume;
        _SFXValueSlider.value = AudioMixerManager.Instance._SFXVolume;
        UpdateMusicValueText(AudioMixerManager.Instance._MusicVolume);
        UpdateSFXValueText(AudioMixerManager.Instance._SFXVolume);

    }

    public void UpdateMusicValueText(float value)
    {
        _MusicValueText.text = Mathf.RoundToInt(value * 100f).ToString();
    }
    public void UpdateSFXValueText(float value)
    {
        _SFXValueText.text = Mathf.RoundToInt(value * 100f).ToString();
    }
}
