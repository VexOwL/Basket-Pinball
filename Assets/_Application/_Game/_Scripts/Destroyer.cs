using System;
using UnityEngine;

public class Destroyer : MonoBehaviour
{
    public event Action GameOver;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<Ball>())
        {
            GameOver?.Invoke();
            other.gameObject.SetActive(false);
        }
    }
}