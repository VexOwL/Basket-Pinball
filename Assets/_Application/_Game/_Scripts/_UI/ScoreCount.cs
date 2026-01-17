using TMPro;
using UnityEngine;

public class ScoreCount : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;

    private SoundTrigger _soundTrigger;

    private int _score;

    private void Awake()
    {
        _soundTrigger = GetComponent<SoundTrigger>();
    }

    private void Start()
    {
        _score = PlayerPrefs.GetInt(Data.Prefs.Money, 0);

        _scoreText.text = _score.ToString();
    }

    public void AddScore(int score)
    {
        _score += score;

        _scoreText.text = _score.ToString();

        PlayerPrefs.SetInt(Data.Prefs.Money, _score);
        PlayerPrefs.Save();

        _soundTrigger.PlaySound(SoundTrigger.SoundType.Score);
    }
}