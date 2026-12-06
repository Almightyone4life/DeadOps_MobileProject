using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerCharacter _playerCharacter;

    [Header("Spawn Settings")]
    [SerializeField] private Enemy[] _possibleEnemiesToSpawn;
    [SerializeField] private float _spawnRate = 1;
    [SerializeField] private LayerMask _layersToTest;
    [SerializeField] private float _spawnDistanceFromPlayer = 10;
    [SerializeField] private float _timeBetweenSpawnRateChange = 10;
    [SerializeField] private float _spawnRateReductionAmount = 0.1f;
    [SerializeField] private float _minSpawnRate = 0.2f;

    private float _timeSinceLastSpawnRateChange = 0;
    private int _maxSpawnAttempts = 4;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Coroutine _spawnRoutine;

    private void Start()
    {
        StartSpawning();
    }

    public void StartSpawning()
    {
        if (_spawnRoutine != null)
            StopCoroutine(_spawnRoutine);
        _spawnRoutine = StartCoroutine(SpawnRoutine());
    }
    public void StopSpawning()
    {
       if (_spawnRoutine != null)
            StopCoroutine(_spawnRoutine);
    }

    private IEnumerator SpawnRoutine()
    {
        Vector2 spawnPoint;
        while (_playerCharacter != null)
        {
            yield return new WaitForSeconds(_spawnRate);
            // stop spawning if the player is dead
            // become invalid if the player is dead, so we check for null instead of a health check
            if (_playerCharacter == null)
            {
                StopSpawning();
                yield break;
            }

            spawnPoint = GetValidWorldSpawnPoint();
            Enemy enemyToSpawn = ChooseRandomEnemy();
            Spawn(enemyToSpawn, spawnPoint);
        }
    }

    private Enemy ChooseRandomEnemy()
    {
        int randomEnemyIndex;
        // choose a random enemy from the list of possible enemies to spawn
        randomEnemyIndex = Random.Range
            (0, _possibleEnemiesToSpawn.Length);
        // return the chosen enemy
        return _possibleEnemiesToSpawn[randomEnemyIndex];
    }

    public void Spawn(Enemy enemyToSpawn, Vector2 position)
    {
        // spawn the enemy at position and rotate it to face the player
        Enemy newEnemy = Instantiate
            (enemyToSpawn, position, Quaternion.identity);
        newEnemy.Initialize(_playerCharacter);
    }

    public void DestroyAllEnemies()
    {
        // put all enemies in the scene into an array
        Enemy[] enemies = FindObjectsByType<Enemy>
            (FindObjectsSortMode.None);
        // destroy all enemies
        foreach (Enemy enemy in enemies)
        {
            Destroy(enemy.gameObject);
        }
    }

    //Get a valid spawn point in the world that is not colliding with any other objects
    public Vector2 GetValidWorldSpawnPoint()
    {
        //get a random direction from the player
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        //convert player position from Vector3 to Vector2
        Vector2 playerPos = new Vector2
            (_playerCharacter .transform.position.x,
            _playerCharacter.transform.position.y);
        //create point outwards from player pos
        Vector2 testPoint = playerPos
            + (randomDirection * _spawnDistanceFromPlayer);
        //test if the point is valid by checking if it collides with any other objects in the world
        for (int i = 0; i < _maxSpawnAttempts; i++)
        {
            // if no collision, return the point
            // radius here is roughly the size of the enemy prefab, so that it doesn't spawn inside other objects
            if (Physics2D.OverlapCircle
                (testPoint, .5f, _layersToTest) == null)
                return testPoint;
            // otherwise rotate 90 degrees and try again
            else
                testPoint = new Vector2(testPoint.y, -testPoint.x);
        }
        Debug.Log("Could not spawn");
        // done our loop and testpoint is still default, return zero vector
        return testPoint = Vector2.zero;

    }

    // Update is called once per frame
    void Update()
    {
        // increase spawn cooldown
        _timeSinceLastSpawnRateChange += Time.deltaTime;
        // if our time since last reduction has met required time, reduce spawn rate
        if(_timeSinceLastSpawnRateChange
            >= _timeBetweenSpawnRateChange)
        {
            // reduce spawn rate
            _spawnRate -= _spawnRateReductionAmount;
            // make sure spawn cooldown doesn't go below minimum
            _spawnRate -= _spawnRateReductionAmount;
            // make sure we don't go below minimum spawn rate
            if (_spawnRate < _minSpawnRate)
                _spawnRate = _minSpawnRate;
            // reset our seconds tracker to count again
            _timeSinceLastSpawnRateChange = 0;
        }
    }
}
