using UnityEngine;

[RequireComponent(typeof(FadeAnimation))]
public class TransitionalObject : MonoBehaviour
{
    [SerializeField] protected float _transitionTime = 0.5f;

    protected FadeAnimation _fadeAnimation;

    private void Awake()
    {
        _fadeAnimation = GetComponent<FadeAnimation>();
    }
}