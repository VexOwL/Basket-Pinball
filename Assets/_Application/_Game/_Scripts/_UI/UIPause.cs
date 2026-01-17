using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIPause : MonoBehaviour, IButtonManager
{
    //[SerializeField] private InterstitialAd _interstitialAd;
    
    [Header("Buttons:")]
    [SerializeField] private Button _buttonContinue;
    [SerializeField] private Button _buttonMenu;

    private SoundTrigger _soundTrigger;

    private void OnEnable()
    {
        Time.timeScale = 0;
    }

    private void Awake()
    {
        _soundTrigger = GetComponent<SoundTrigger>();

        SignButtons();
    }

    public void ContinueGame()
    {
        gameObject.SetActive(false);

        if (Time.timeScale == 0)
        {
            Time.timeScale = 1;
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene(Data.Scene.Game);
    }

    public void LoadMenu()
    {
        if (Time.timeScale == 0)
        {
            Time.timeScale = 1;
        }

        InterstitialAd.Instance.ShowAd();

        SceneManager.LoadScene(Data.Scene.Menu);
    }

    public void SignButtons()
    {
        _buttonContinue.onClick.AddListener(ContinueGame);
        _buttonContinue.onClick.AddListener(() => _soundTrigger.PlaySound());

        _buttonMenu.onClick.AddListener(LoadMenu);
        _buttonMenu.onClick.AddListener(() => _soundTrigger.PlaySound());
    }
}