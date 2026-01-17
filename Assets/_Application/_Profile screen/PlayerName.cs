using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_InputField))]
public class PlayerName : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    private TMP_InputField _inputField;
    private string _playerName;

    private void Awake()
    {
        _inputField = GetComponent<TMP_InputField>();
        
        SignButtons();
    }

    private void OnEnable()
    {
        _inputField.text = PlayerPrefs.GetString("PlayerName");
    }

    public void SetName()
    {
        _playerName = _nameText.text;
    }

    public void SaveName()
    {
        PlayerPrefs.SetString("PlayerName", _playerName);
    }

    private void SignButtons()
    {
        _inputField.onValueChanged.AddListener((flag) => SetName());
        _inputField.onValueChanged.AddListener((flag) => SaveName());
        
        _inputField.onEndEdit.AddListener((flag) => SetName());
        _inputField.onEndEdit.AddListener((flag) => SaveName());
    }

}