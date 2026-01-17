using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(SpriteRenderer))]
public class FadeAnimation : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;

    protected void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Transition(float duration)
    {
        DOTween.Sequence().Append(FadeIn(duration/2)).Append(FadeOut(duration/2));
    }

    public Tween FadeIn(float duration)
    {
        return _spriteRenderer.DOFade(1f, duration);
    }

    public Tween FadeOut(float duration)
    {
        return _spriteRenderer.DOFade(0f, duration);
    }
}
