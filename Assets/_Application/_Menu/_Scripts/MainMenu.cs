using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour, IButtonManager
{
    [Header("References:")]
    [SerializeField] private GameObject _settings;
    
    [Header("Buttons:")]
    [SerializeField] private Button _buttonPlay;
    [SerializeField] private Button _buttonSettings;

    private SoundTrigger _soundTrigger;

    private void OnEnable()
    {
        TrackingUserExperience.Instance?.ScreenСhange(TrackingUserExperience.NameView.MenuScreen);
    }

    private void Awake()
    {
        _soundTrigger = GetComponent<SoundTrigger>();
        
        _settings.SetActive(false);

        SignButtons();
    }

    public void OpenSettings()
    {
        _settings.SetActive(true);
        gameObject.SetActive(false);
    }

    public void SignButtons()
    {
        _buttonPlay.onClick.AddListener(() => SceneManager.LoadScene(Data.Scene.Game));
        _buttonPlay.onClick.AddListener(() => _soundTrigger.PlaySound());

        _buttonSettings.onClick.AddListener(OpenSettings);
        _buttonSettings.onClick.AddListener(() => _soundTrigger.PlaySound());
    }
}
