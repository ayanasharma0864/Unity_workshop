using UnityEngine;

public class Bomb : MonoBehaviour
{
    float killY;

    void Start()
    {
        Camera c = Camera.main;
        killY = c.transform.position.y - c.orthographicSize - 1f;
    }

    void Update()
    {
        if (transform.position.y < killY) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance.LoseLife();
            Destroy(gameObject);
        }
    }
}
