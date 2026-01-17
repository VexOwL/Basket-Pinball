using UnityEngine;
using UnityEngine.UI;

public class UIScrollView : MonoBehaviour, IButtonManager
{
    [SerializeField] private Button _close;

    private SoundTrigger _soundTrigger;

    void Awake()
    {
        SignButtons();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void SignButtons()
    {
        _close.onClick.AddListener(Close);
        _close.onClick.AddListener(() => _soundTrigger.PlaySound(SoundTrigger.SoundType.Press));
    }
}