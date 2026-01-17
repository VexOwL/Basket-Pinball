using UnityEngine;

public class SoundPlayer : AudioPlayer 
{
    [SerializeField] private SoundTrigger[] _audioTriggers;
    [SerializeField] private SOSounds _sounds;

    private void Start()
    {
        SetState();

        for (int i = 0; i < _audioTriggers.Length; i++)
        {
            _audioTriggers[i].TriggerSound += TriggerSound;
        }
    }

    private void SetState()
    {
        bool state = PlayerPrefs.GetInt(Data.Prefs.Sound, 1) != 0;

        Toggle(state);
    }

    private void TriggerSound(object sender, SoundTrigger.TriggerSoundEventArgs args)
    {
        switch (args.SoundType)
        {
            case SoundTrigger.SoundType.Score:
                PlayOneSound(_sounds.TakePoint);
                break;

            case SoundTrigger.SoundType.Whoosh:
                PlayOneSound(_sounds.Whooshes);
                break;

            case SoundTrigger.SoundType.Press:
                PlayOneSound(_sounds.Clicks);
                break;

            case SoundTrigger.SoundType.GameOver:
                PlayOneSound(_sounds.GameOver);
                break;
        }
    }

    private void PlayOneSound(AudioClip[] array)
    {
        int i = Random.Range(0, array.Length);
        _audioSource.PlayOneShot(array[i]);
    }

    private void OnDisable()
    {
        for (int i = 0; i < _audioTriggers.Length; i++)
        {
            _audioTriggers[i].TriggerSound -= TriggerSound;
        }
    }
}