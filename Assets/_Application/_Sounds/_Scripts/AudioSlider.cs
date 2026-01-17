using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class AudioSlider : MonoBehaviour
{
    [SerializeField] private AudioPlayer _sound, _music;

    private Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
        
        _slider.onValueChanged.AddListener((flag) => SetSoundVolume(_slider.value / 10));

        float savedValue = PlayerPrefs.GetFloat(Data.Prefs.Sound, Data.DefaultVolume);
        _slider.value = savedValue * 10;
    }

    private void SetSoundVolume(float volume = 0.5f)
    {
        float soundVolume = volume;
        float musicVolume = volume;

        _sound.SetVolume(soundVolume);
        _music.SetVolume(musicVolume);

        PlayerPrefs.SetFloat(Data.Prefs.Sound, soundVolume);
        PlayerPrefs.SetFloat(Data.Prefs.Music, musicVolume);
        PlayerPrefs.Save();
    }
}