using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIGameOver : MonoBehaviour, IButtonManager
{   
    //[SerializeField] private InterstitialAd _interstitialAd;
    
    [Header("Buttons:")]
    [SerializeField] private Button _buttonRestart;
    [SerializeField] private Button _buttonMenu;

    private SoundTrigger _soundTrigger;

    private void Awake()
    {
        _soundTrigger = GetComponent<SoundTrigger>();

        SignButtons();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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
        _buttonRestart.onClick.AddListener(Restart);
        _buttonRestart.onClick.AddListener(() => _soundTrigger.PlaySound());

        _buttonMenu.onClick.AddListener(LoadMenu);
        _buttonMenu.onClick.AddListener(() => _soundTrigger.PlaySound());
    }
}