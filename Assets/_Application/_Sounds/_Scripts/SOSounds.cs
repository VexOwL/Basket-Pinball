using UnityEngine;

[CreateAssetMenu(fileName = "Sounds", menuName = "ScriptableObjects/Sounds", order = 2)]
public class SOSounds : ScriptableObject
{
    [field: SerializeField] public AudioClip[] Clicks { get; private set; }
    [field: SerializeField] public AudioClip[] TakePoint { get; private set; }
    [field: SerializeField] public AudioClip[] Whooshes { get; private set; }
    [field: SerializeField] public AudioClip[] GameOver { get; private set; }
}