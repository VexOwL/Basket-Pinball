using System;
using UnityEngine;

public class SoundTrigger : MonoBehaviour
{
    public enum SoundType { Press, Score, Whoosh, GameOver }

    public event EventHandler<TriggerSoundEventArgs> TriggerSound;
    public class TriggerSoundEventArgs
    {
        public SoundType SoundType;
    }

    public void PlaySound(SoundType type = SoundType.Press)
    {
        TriggerSound?.Invoke(this, new TriggerSoundEventArgs { SoundType = type });
    }
}