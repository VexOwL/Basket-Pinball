using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class DisplayHighscore : MonoBehaviour
{
    private TMP_Text _highscoreText;

    private void Awake()
    {
        _highscoreText = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        string highscore = PlayerPrefs.GetInt(Data.Prefs.Highscore, 0).ToString();

        _highscoreText.text = highscore;
    }
}