using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Zombie Settings")]
    [SerializeField] private Zombie _zombiePrefab;
    [SerializeField] private UnitSpawner _unitSpawner;
    [SerializeField] private Transform _player;

    [Header("Spawn Settings")]
    [SerializeField] private float _spawnInterval = 3f;
    [SerializeField] private float _spawnDistance = 12f;
    [SerializeField] private int _maxZombies = 20;

    private float _spawnTimer;
    private int _currentZombieCount;

    private void Update()
    {
        if (_player == null || _zombiePrefab == null || _unitSpawner == null)
            return;

        if (_currentZombieCount >= _maxZombies)
            return;

        _spawnTimer += Time.deltaTime;

        if (_spawnTimer >= _spawnInterval)
        {
            SpawnZombie();
            _spawnTimer = 0f;
        }
    }

    private void SpawnZombie()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        Vector3 spawnPosition = _player.position + new Vector3(
            randomDirection.x * _spawnDistance,
            0f,
            randomDirection.y * _spawnDistance
        );

        GameObject spawnPoint = new GameObject("TemporarySpawnPoint");
        spawnPoint.transform.position = spawnPosition;

        Zombie newZombie = (Zombie)_unitSpawner.Spawn(
            _zombiePrefab,
            spawnPoint.transform
        );

        Destroy(spawnPoint);

        if (newZombie == null)
            return;

        newZombie.Initialize(this);

        _currentZombieCount++;

        UpdateHUD();
    }

    public void ZombieDied()
    {
        _currentZombieCount = Mathf.Max(0, _currentZombieCount - 1);

        UpdateHUD();
    }

    private void UpdateHUD()
    {
        GameHUDController hud =
            FindFirstObjectByType<GameHUDController>();

        if (hud != null)
        {
            hud.UpdateZombieCount(_currentZombieCount, _maxZombies);
        }
    }
}
