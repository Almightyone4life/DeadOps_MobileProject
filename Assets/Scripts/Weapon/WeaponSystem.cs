using System;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.Events;

public class WeaponSystem : MonoBehaviour
{
    AudioClip _weaponFireSFX;
    public UnityEvent Weapon1Fire;

    public string Name { get; private set; }
    // General
    int _damage = 5;
    float _moveSpeed = 5;
    float _lifetime = 2;
    float _cooldown = 1;
    private Projectile _projectile = null;

    // detection
    private bool _onlyFireIfNearbyTargets = false;
    //{Range(1, 20)]
    private float _detectionRadius = 10;
    private ContactFilter2D _targetFilter;

    // Bomb
    public string BombName { get; private set; }
    Bomb _bombObject;
    float _bombCooldown = 1;

    [Header("Rapid Fire Timer")]
    private float _attackTimer;

    private float _rapidFireTimer;
    private float _rapidFireCooldown;
    private bool _rapidFireActive;

    [SerializeField] private InputHandler _inputHandler;

    private float _bombCooldownTimer;

    private List<Collider2D> _targetsDetected = new List<Collider2D>();
    private Vector2 _direction = Vector2.zero;

    public void SetupWeapon(WeaponData data)
    {
        // assign the data into local variable
        Name = data.Name;
        _damage = data.Damage;
        _moveSpeed = data.MoveSpeed;
        _lifetime = data.Lifetime;
        _cooldown = data.Cooldown;
        _projectile = data.Projectile;
        _onlyFireIfNearbyTargets = data.OnlyFireIfNearbyTargets;
        _detectionRadius = data.DetectionRadius;
        _targetFilter = data.TargetFilter;
        BombName = data.BombName;
        _bombObject = data.Bomb;
        _bombCooldown = data.BombCooldown;
    }

    private void Start()
    {
        //(MethodNamel, delay, repeatRate)
        _attackTimer = _cooldown;
        

    }
    public void IncreaseDamage(int increaseAmount)
    {
        _damage += increaseAmount;
        Debug.Log("Increase damage");
    }

    public void DecreaseBombCooldown(float decreaseAmount)
    {
        _bombCooldown -= decreaseAmount;
        Debug.Log("Decrease Bomb CD.");
    }
    public void ActivateRapidFire(float duration, float rapidFireCooldown)
    {
        _rapidFireActive = true;
        _rapidFireTimer = duration;
        _rapidFireCooldown = rapidFireCooldown;

        Debug.Log("Rapid fire activated!");
    }

    // Update is called once per frame
    private void Attack()
    {
        if (_onlyFireIfNearbyTargets)
        {
            Collider2D target = DetectClosestTarget();
            // If no target is detected, do not fire
            if (target == null) return;

            _direction = target.transform.position - transform.position;
            //get direction to target and normalize it
            _direction.Normalize();
            Debug.Log(target.gameObject.name);
        }
        if (_weaponFireSFX != null)
        {
            AudioSource audioSource = AudioHelper.PlayClip2D(_weaponFireSFX, 1);
            audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
        }
        Weapon1Fire?.Invoke();
        Projectile newProjectile = Instantiate
            (_projectile, transform.position, Quaternion.identity);
        newProjectile.Spawn(_direction, _damage);
        //remove projectile after lifetime
        Destroy(newProjectile.gameObject, _lifetime);
    }

    public void DecreaseCooldown(float amount)
    {
        _cooldown -= amount;
        //dont allow cooldown to go below 0
        if (_cooldown < 0.1f)
            _cooldown = 0.1f;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _detectionRadius);
    }

    private Collider2D DetectClosestTarget()
    {
        //detect
        Physics2D.OverlapCircle(transform.position, _detectionRadius,
            _targetFilter, _targetsDetected);
        //if no targets detected, return null
        if (_targetsDetected == null) return null;
        //test for closest target
        //use these variables to store the closest target and its distance
        Collider2D closestTarget = null;
        float closestDistance = Mathf.Infinity;
        //float
        foreach (Collider2D target in _targetsDetected)
        {
            Vector3 distanceVector = target.transform.position - transform.position;
            //get length of distance vector
            float currentDistance = distanceVector.sqrMagnitude;
            //if current distance is less than closest distance, update closest target and closest distance
            if (currentDistance <= closestDistance)
            {
                closestTarget = target;
                closestDistance = currentDistance;
            }

        }
        //return closest target
        return closestTarget;
    }

    private void Update()
    {
        //Bomb cooldown
        if (_bombCooldownTimer > 0)
        {
            _bombCooldownTimer -= Time.deltaTime;
        }

        //Rapid Fire duration
        if (_rapidFireActive)
        {
            _rapidFireTimer -= Time.deltaTime;

            if (_rapidFireTimer <= 0)
            {
                _rapidFireActive = false;
                Debug.Log("Rapid fire ended!");
            }
        }

        // Automatic projectile firing
        _attackTimer -= Time.deltaTime;

        if (_attackTimer <= 0)
        {
            Attack();

            float currentCooldown = _rapidFireActive
                ? _rapidFireCooldown
                : _cooldown;

            _attackTimer = currentCooldown;
        }
    }

    private void SpawnBomb()
    {
        Debug.Log("SpawnBomb was called!");

        if (_bombObject == null)
        {
            Debug.LogError("Bomb prefab is not assigned!");
            return;
        }

        if (_bombCooldownTimer > 0)
        {
            Debug.Log("Bomb is on cooldown!");
            return;
        }

        Instantiate(_bombObject, transform.position, Quaternion.identity);
        Debug.Log("Bomb spawned!");

        _bombCooldownTimer = _bombCooldown;
    }

    private void OnEnable()
    {
        if (_inputHandler != null)
            _inputHandler.BombPressed += SpawnBomb;
    }

    private void OnDisable()
    {
        if (_inputHandler != null)
            _inputHandler.BombPressed -= SpawnBomb;
    }
}

