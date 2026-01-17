using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System;
using TMPro;
using Cysharp.Threading.Tasks;
using System.Threading;

public class GameUI : MonoBehaviour, IButtonManager
{
    [Header("References:")]
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private Destroyer _exit;
    [SerializeField] private GameObject _pauseScreen, _gameOverScreen, _timeOverScreen;

    [Header("Buttons:")]
    [SerializeField] private Button _menuButton;

    private SoundTrigger _soundTrigger;
    private CompositeDisposable _timerDisposables = new CompositeDisposable();
    private CancellationTokenSource _timerCancellationTokenSource;
    private float _timerDuration = 10;

    private void Awake()
    {
        _soundTrigger = GetComponent<SoundTrigger>();

        SignButtons();
        ResetTimer();

        _exit.GameOver += () => EnableGameOver();
    }

    public void ResetTimer()
    {
        _timerDisposables.Clear();
        _timerCancellationTokenSource?.Cancel();

        _timerCancellationTokenSource = new CancellationTokenSource();

        StartCountdown(_timerCancellationTokenSource.Token).Forget();

        Observable.Timer(TimeSpan.FromSeconds(_timerDuration))
            .Subscribe(_ =>
            {
                if (!_timerCancellationTokenSource.Token.IsCancellationRequested)
                    OnTimerComplete();
            })
            .AddTo(_timerDisposables);
    }

    private async UniTaskVoid StartCountdown(CancellationToken token)
    {
        int remainingTime = (int)_timerDuration;

        _timerText.text = remainingTime.ToString();

        while (remainingTime > 0 && !token.IsCancellationRequested)
        {
            await UniTask.Delay(1000, cancellationToken: token);

            remainingTime--;

            if (_timerText != null && !token.IsCancellationRequested)
            {
                _timerText.text = remainingTime.ToString();
            }
        }

        if (!token.IsCancellationRequested)
        {
            if (_timerText != null)
            {
                _timerText.text = "0";
            }
        }
    }

    private void OnTimerComplete()
    {
        _timeOverScreen.SetActive(true);

        _soundTrigger.PlaySound(SoundTrigger.SoundType.GameOver);

        _exit.GameOver -= () => EnableGameOver();
    }

    public void EnableGameOver()
    {
        StopTimer();

        _gameOverScreen.SetActive(true);

        _soundTrigger.PlaySound(SoundTrigger.SoundType.GameOver);
    }

    private void StopTimer()
    {
        if (_timerCancellationTokenSource != null)
        {
            _timerCancellationTokenSource.Cancel();
        }

        _timerDisposables.Clear();
    }

    public void EnablePause()
    {
        _pauseScreen.SetActive(true);
    }

    public void SignButtons()
    {
        _menuButton.onClick.AddListener(EnablePause);
        _menuButton.onClick.AddListener(() => _soundTrigger.PlaySound());
    }

    private void OnDestroy()
    {
        _exit.GameOver -= () => EnableGameOver();
        
        _timerDisposables.Dispose();

        if (_timerCancellationTokenSource != null)
        {
            _timerCancellationTokenSource.Cancel();
            _timerCancellationTokenSource.Dispose();
        }
    }
}
