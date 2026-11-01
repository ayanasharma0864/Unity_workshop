using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public GameObject bombPrefab;
    public float spawnInterval = 1f;
    [Range(0f, 1f)] public float bombChance = 0.25f;
    public float topMargin = 1f;
    public float sideMargin = 0.5f;

    float timer;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (coinPrefab == null || bombPrefab == null)
        {
            Debug.LogError("Spawner: prefabs not assigned. Run Tools > Setup Catcher Game.", this);
            enabled = false;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval) { timer = 0f; Spawn(); }
    }

    void Spawn()
    {
        GameObject prefab = Random.value < bombChance ? bombPrefab : coinPrefab;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        float x = Random.Range(-halfW + sideMargin, halfW - sideMargin);
        float y = cam.transform.position.y + halfH + topMargin;
        Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity);
    }
}
