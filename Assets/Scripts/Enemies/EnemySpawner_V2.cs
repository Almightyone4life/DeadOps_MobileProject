using System.Collections;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class EnemySpawner_V2 : MonoBehaviour
{
    [SerializeField] private PlayerCharacter _playerCharacter;
    public Enemy EnemyPrefab;

    public int minEnemiesPerBatch = 1;

    public int maxEnemiesPerBatch = 3;

    public float minSpawnInterval = 3f;
    public float maxSpawnInterval = 5f;
    public float spawnRadius = 2f;

    // Update is called once per frame
    void Start()
    {
        StartCoroutine(spawnEnemies());
    }

    private IEnumerator spawnEnemies()
    {
        while(true)
        {
            float interval = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(interval);

            int enemiesBatchSize = Random.Range(minEnemiesPerBatch, maxEnemiesPerBatch);
            for (int i = 0; i < enemiesBatchSize; i++)
            {
                Vector2 spawnOffset = Random.insideUnitCircle * spawnRadius;
                Vector2 spawnPosition = (Vector2)gameObject.transform.position * spawnOffset;

                Enemy newEnemy = Instantiate(EnemyPrefab, spawnPosition, Quaternion.identity);
                newEnemy.Initialize(_playerCharacter);
            }
        }
    }
}
