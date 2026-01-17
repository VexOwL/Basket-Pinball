using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject _ballPrefab;
    //[SerializeField] private Transform _spawnPoint;

    private void Start()
    {
        var ball = Instantiate(_ballPrefab, transform.position, Quaternion.identity).GetComponent<Rigidbody2D>();

        Vector2 direction = new Vector2(Random.Range(-5f, 5f), -5f);

        ball.AddForce(direction * 10f, ForceMode2D.Impulse);
    }
}