using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    public GameObject greenBoxPrefab;
    public GameObject redBoxPrefab;

    public float spawnInterval = 0.7f;
    public float minX = -7f;
    public float maxX = 7f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnBox();
            timer = 0f;
        }
    }

    void SpawnBox()
    {
        float xPos = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(xPos, transform.position.y, 0);

        GameObject prefabToSpawn = Random.value > 0.5f ? greenBoxPrefab : redBoxPrefab;

        Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
    }
}
