using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public abstract class AudioPlayer : MonoBehaviour
{
    protected AudioSource _audioSource;

    public virtual void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void SetVolume(float volume)
    {
        _audioSource.volume = volume;
    }

    public void Toggle(bool state)
    {
        _audioSource.mute = !state;
    }

    protected void SetState(string playerPrefs, float defaultValue)
    {
        bool state = PlayerPrefs.GetInt(playerPrefs, 1) != 0;
        Toggle(state);

        float volume = PlayerPrefs.GetFloat(playerPrefs, defaultValue);
        SetVolume(volume);
    }
}