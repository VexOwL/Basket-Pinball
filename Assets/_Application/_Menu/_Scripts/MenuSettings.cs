using UnityEngine;
using UnityEngine.UI;

#if PLATFORM_IOS
using UnityEngine.iOS;
#endif

public class MenuSettings : MonoBehaviour, IButtonManager
{
    [Header("References:")]
    [SerializeField] private MainMenu _mainMenu;
    [SerializeField] private UIScrollView _privacyPanel, _termsPanel;

    [Header("Buttons:")]
    [SerializeField] private Button _buttonClose;
    [SerializeField] private Button _buttonPrivacy, _buttonTerms, _buttonRateUs, _buttonWriteUs;

    private SoundTrigger _soundTrigger;

    private void OnEnable()
    {
        TrackingUserExperience.Instance?.ScreenСhange(TrackingUserExperience.NameView.SettingsScreen);
    }

    private void Awake()
    {
        _soundTrigger = GetComponent<SoundTrigger>();

        SignButtons();
    }

    public void Close()
    {
        _mainMenu.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }

    public void OpenPrivacy()
    {
        _privacyPanel.gameObject.SetActive(true);
    }

    public void OpenTerms()
    {
        _termsPanel.gameObject.SetActive(true);
    }

    public void OpenLinkRateUs()
    {
#if PLATFORM_IOS
        Device.RequestStoreReview();
#endif
    }

    public void OpenLinkWriteUs()
    {
        Application.OpenURL($"mailto:tahasincd26@gmail.com");
    }

    public void SignButtons()
    {
        _buttonClose.onClick.AddListener(Close);
        _buttonClose.onClick.AddListener(() => _soundTrigger.PlaySound());

        //_buttonPrivacy.onClick.AddListener(OpenPrivacy);
        //_buttonPrivacy.onClick.AddListener(() => _soundTrigger.PlaySound());

        //_buttonTerms.onClick.AddListener(OpenTerms);
        //_buttonTerms.onClick.AddListener(() => _soundTrigger.PlaySound());

        //_buttonRateUs.onClick.AddListener(OpenLinkRateUs);
        //_buttonRateUs.onClick.AddListener(() => _soundTrigger.PlaySound());

        _buttonWriteUs.onClick.AddListener(OpenLinkWriteUs);
        _buttonWriteUs.onClick.AddListener(() => _soundTrigger.PlaySound());
    }
}