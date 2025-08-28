using UnityEngine;

public class BalloonSpawner : MonoBehaviour
{
    public GameObject balloonPrefab;
    public float spawnInterval = 1.5f; // cada cuánto aparece un globo
    public float spawnX = 15f;         // posición en X donde aparecen
    public float minY = -3f;           // límite inferior
    public float maxY = 5f;            // límite superior
    public float zPos = 0f;            // fijo en Z (2D)

    float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnBalloon();
        }
    }

    void SpawnBalloon()
    {
        float y = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(spawnX, y, zPos);

        Instantiate(balloonPrefab, spawnPos, Quaternion.identity);
    }
}
