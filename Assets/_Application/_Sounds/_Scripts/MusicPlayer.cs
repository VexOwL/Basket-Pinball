public class MusicPlayer : AudioPlayer
{
    private void Start()
    {
        SetState(Data.Prefs.Music, 0.25f);
    }
}