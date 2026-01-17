using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(Rigidbody2D))]
public class EnvironmentalMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private Vector2 _defaultMoveRange = new Vector2(-3f, 3f);
    [SerializeField] private float _moveDuration = 2f;
    [SerializeField] private Ease movementEase = Ease.InOutSine;

    private Rigidbody2D _rigidbody;
    private Tween movementTween;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void StartMovementWithRange(Vector2 moveRange, float duration)
    {
        movementTween?.Kill();

        float bottomY = moveRange.x;
        float topY = moveRange.y;

        float currentY = transform.position.y;

        float distanceToBottom = Mathf.Abs(currentY - bottomY);
        float distanceToTop = Mathf.Abs(currentY - topY);
        float targetY = (distanceToBottom > distanceToTop) ? bottomY : topY;

        movementTween = _rigidbody.DOMoveY(targetY, duration)
            .SetEase(movementEase)
            .SetLoops(-1, LoopType.Yoyo);
    }

    public void StartMovement(Vector2 moveRange)
    {
        StartMovementWithRange(moveRange, _moveDuration);
    }

    public void StartMovement()
    {
        StartMovementWithRange(_defaultMoveRange, _moveDuration);
    }

    private void OnDisable()
    {
        movementTween?.Kill();
    }

    private void OnDestroy()
    {
        movementTween?.Kill();
    }

    public void StopMovement()
    {
        movementTween?.Kill();
    }
}
