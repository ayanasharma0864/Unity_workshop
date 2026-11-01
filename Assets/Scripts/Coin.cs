using UnityEngine;

public class Coin : MonoBehaviour
{
    public int points = 1;
    float killY;

    void Start()
    {
        Camera c = Camera.main;
        killY = c.transform.position.y - c.orthographicSize - 1f;
    }

    void Update()
    {
        // Missed coins just disappear, no life lost
        if (transform.position.y < killY) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance.AddScore(points);
            Destroy(gameObject);
        }
    }
}
