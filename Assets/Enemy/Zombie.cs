using UnityEngine;

public class Zombie : Unit
{
    [Header("Zombie Settings")]
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private int _pointsOnDeath = 100;
    
    private Transform _player;
    private ZombieSpawner _zombieSpawner;

    public void Initialize(ZombieSpawner spawner)
    {
        _zombieSpawner = spawner;
    }

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            _player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (_player == null)
            return;

        Vector3 direction = _player.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude > 1f)
        {
            transform.position +=
                direction.normalized * _moveSpeed * Time.deltaTime;
        }
    }

    // Called when zombie health reaches zero.
    protected override void Die()
    {
        
        if (_zombieSpawner != null)
        {
            _zombieSpawner.ZombieDied();
        }
        GameHUDController hud =
            FindFirstObjectByType<GameHUDController>();

        if (hud != null)
        {
            hud.AddPoints(_pointsOnDeath);
        }
        AudioSource audioSource = AudioHelper.PlayClip2D(_dieSFX, .5f);
        audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
        Destroy(gameObject);
    }
}