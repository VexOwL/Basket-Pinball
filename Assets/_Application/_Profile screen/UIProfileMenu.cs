using UnityEngine;
using UnityEngine.UI;

public class UIProfileMenu : MonoBehaviour
{
    [SerializeField] private Button _buttonBack;

    private void Awake()
    {
        _buttonBack.onClick.AddListener(() => gameObject.SetActive(false));
    }
}