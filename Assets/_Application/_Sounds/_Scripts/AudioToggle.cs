using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class AudioToggle : MonoBehaviour, IButtonManager
{
	[SerializeField] private AudioPlayer _sound, _music;
    private bool _audioOn;
    private Toggle _toggle;
    private SoundTrigger _soundTrigger;

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
        _soundTrigger = GetComponent<SoundTrigger>();

        _audioOn = PlayerPrefs.GetInt(Data.Prefs.Sound, 1) != 0;

        _toggle.isOn = _audioOn;
    }

    public void SoundSwitch()
    {
        _audioOn = _toggle.isOn;

        _sound.Toggle(_audioOn);
        _music.Toggle(_audioOn);

        if (_audioOn)
        {
            PlayerPrefs.SetInt(Data.Prefs.Sound, 1);
            PlayerPrefs.SetInt(Data.Prefs.Music, 1);
        }
        else
        {
            PlayerPrefs.SetInt(Data.Prefs.Sound, 0);
            PlayerPrefs.SetInt(Data.Prefs.Music, 0);
        }
    }

    public void SignButtons()
    {
        _toggle.onValueChanged.AddListener((flag) => SoundSwitch());
        _toggle.onValueChanged.AddListener((flag) => _soundTrigger.PlaySound());
    }
}   