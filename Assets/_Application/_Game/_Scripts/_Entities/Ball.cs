using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private ScoreCount _scoreCount;
    [SerializeField] private float _startPower = 10;

    public void AddScore()
    {
        _scoreCount.AddScore(1);
    }

    private void Start()
    {
        Rigidbody2D rigidbody = GetComponent<Rigidbody2D>();
        
        Vector2 direction = new Vector2(Random.Range(-5f, 5f), -2f);

        rigidbody.AddForce(direction * _startPower, ForceMode2D.Impulse);
    }
}