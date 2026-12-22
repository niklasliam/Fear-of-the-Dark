using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

/// <summary>
/// The logic for the Slider that is used to adjust the game volume.
/// </summary>
public class VolumeSlider : MonoBehaviour
{
    private const string MasterVolume = "MasterVolume";
    [FormerlySerializedAs("volumeSlider")]
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private TMP_Text _volumeText;


    private void Start()
    {
        float _savedVolume = PlayerPrefs.GetFloat(MasterVolume, 1f);
        _volumeSlider.value = _savedVolume;
        AudioListener.volume = _savedVolume;
        UpdateVolumeText(_savedVolume);
        _volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    /// <summary>
    /// To set and save the volume value of the game.
    /// </summary>
    /// <param name="_value">Value for how loud the sound is</param>
    private void OnVolumeChanged(float _value)
    {
        AudioListener.volume = _value;
        PlayerPrefs.SetFloat(MasterVolume, _value);
        UpdateVolumeText(_value);
    }

    /// <summary>
    /// Will display the current value for the volume settings.
    /// </summary>
    /// <param name="_value">The value for the sound volume</param>
    private void UpdateVolumeText(float _value)
    {
        _volumeText.text = Mathf.RoundToInt(_value * 100f) + "%";
    }
}
