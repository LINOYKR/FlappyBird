using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject pipePrefab;
    [SerializeField] private float spawnInterval = 2.5f;
    [SerializeField] private float minHeight = -1.5f;
    [SerializeField] private float maxHeight = 1.5f;

    private float timer;

    private void Start()
    {
        SpawnPipe();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnPipe();
            timer = 0f;
        }
    }

    private void SpawnPipe()
    {
        float randomHeight = UnityEngine.Random.Range(minHeight, maxHeight);

        Vector3 spawnPosition = new Vector3(
            transform.position.x,
            randomHeight,
            0f
        );

        Instantiate(pipePrefab, spawnPosition, Quaternion.identity);
    }
}