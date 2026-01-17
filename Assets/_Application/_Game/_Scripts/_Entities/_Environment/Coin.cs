using UnityEngine;
using UniRx;
using DG.Tweening;

public class Coin : TransitionalObject
{
    [SerializeField] private ScoreCount _scoreCount;
    [SerializeField] private Vector2 _heightRange;
    [SerializeField] private Vector2 _widthRange;

    private CompositeDisposable _currentRepositionTimer = new CompositeDisposable();

    private void Start()
    {
        Reposition();
    }

    private void Reposition()
    {
        _currentRepositionTimer.Dispose();
        _currentRepositionTimer = new CompositeDisposable();

        _fadeAnimation.FadeOut(_transitionTime / 2);

        // Wait for half transition time, then change position
        Observable.Timer(System.TimeSpan.FromSeconds(_transitionTime / 2))
            .Subscribe(_ =>
            {
                transform.position = new Vector2(Random.Range(_widthRange.x, _widthRange.y), Random.Range(_heightRange.x, _heightRange.y));

                // Start fade in after position changes
                _fadeAnimation.FadeIn(_transitionTime / 2);
            })
            .AddTo(_currentRepositionTimer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Ball>())
        {
            _scoreCount.AddScore(1);
            Reposition();
        }
    }

    private void OnDestroy()
    {
        _currentRepositionTimer.Dispose();
    }
}
