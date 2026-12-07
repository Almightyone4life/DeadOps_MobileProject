using UnityEngine;
using UnityEngine.EventSystems;

public class Zombie : Unit
{
    [Header("Zombie Settings")]
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private int _pointsOnDeath = 100;
    [SerializeField] private ParticleSystem _deathVFX;
    [SerializeField] private SpriteRenderer _sprite;


    private Transform _player;
    private ZombieSpawner _zombieSpawner;
    private Vector2 _direction;
    private const float FlipDeadband = 0.1f;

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

    private void FixedUpdate()
    {
       _direction = (_player.position - transform.position).normalized;
        FlipSprite(_direction.x);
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
        Instantiate(_deathVFX, transform.position, Quaternion.identity);
        AudioSource audioSource = AudioHelper.PlayClip2D(_dieSFX, .5f);
        audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
        Destroy(gameObject);
    }

    private void FlipSprite(float horizontalDirection)
    {
        // Deadband stops rapid flipping when aligned vertically with the player
        if (Mathf.Abs(horizontalDirection) < FlipDeadband) return;

        // Method A: Flip visual sprite only (assumes default sprite faces RIGHT)
        _sprite.flipX = horizontalDirection < 0f;
    }
}