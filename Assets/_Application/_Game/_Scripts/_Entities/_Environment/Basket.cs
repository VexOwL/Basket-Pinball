using UnityEngine;
using UniRx;

[RequireComponent(typeof(Collider2D))]
public class Basket : TransitionalObject
{
    [SerializeField] private GameUI _gameUI;
    [SerializeField] private Vector2 _heightRange;
    [SerializeField] private float _repositionDelay = 1f;

    private CompositeDisposable _currentRepositionTimer = new CompositeDisposable();
    private EnvironmentalMovement _movement;
    private Collider2D _trigger;
    private float _playerHitCount;

    private void Start()
    {
        _movement = GetComponent<EnvironmentalMovement>();
        _trigger = GetComponent<Collider2D>();

        Reposition();
    }

    private void Reposition()
    {
        _currentRepositionTimer.Dispose();
        _currentRepositionTimer = new CompositeDisposable();

        Observable.Timer(System.TimeSpan.FromSeconds(_repositionDelay))
            .Subscribe(_ =>
            {
                _fadeAnimation.FadeOut(_transitionTime / 2);

                Observable.Timer(System.TimeSpan.FromSeconds(_transitionTime / 2))
                    .Subscribe(__ =>
                    {
                        transform.position = new Vector2(transform.position.x, Random.Range(_heightRange.x, _heightRange.y));

                        if (Random.Range(0, 2) == 0)
                        {
                            transform.position *= new Vector2(-1, 1);
                            transform.localScale *= new Vector2(-1, 1);
                        }

                        // Start fade in after position changes
                        _fadeAnimation.FadeIn(_transitionTime / 2);
                    })
                    .AddTo(_currentRepositionTimer);

                _trigger.enabled = true;

                if (_playerHitCount > 5)
                {
                    _movement.StartMovement(_heightRange);
                }
            })
            .AddTo(_currentRepositionTimer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Ball>())
        {
            _gameUI.ResetTimer();

            _playerHitCount++;
            _trigger.enabled = false;

            Reposition();
        }
    }

    private void OnDestroy()
    {
        _currentRepositionTimer.Dispose();
    }
}
