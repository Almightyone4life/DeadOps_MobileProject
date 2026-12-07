using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _fireRate = 0.5f;
    [SerializeField] private float _shootRange = 15f;
    [SerializeField] private AudioClip _shootSFX;
    [SerializeField] private ParticleSystem _shootVFX;
    private float _fireTimer;

    private void Update()
    {
        _fireTimer -= Time.deltaTime;

        Zombie target = FindNearestZombie();

        if (target != null && _fireTimer <= 0f)
        {
            Shoot(target);
            _fireTimer = _fireRate;
        }
    }

    private Zombie FindNearestZombie()
    {
        Zombie[] zombies =
            FindObjectsByType<Zombie>(FindObjectsSortMode.None);

        Zombie nearestZombie = null;
        float closestDistance = _shootRange;

        foreach (Zombie zombie in zombies)
        {
            float distance = Vector3.Distance(
                transform.position,
                zombie.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestZombie = zombie;
            }
        }

        return nearestZombie;
    }

    private void Shoot(Zombie target)
    {
        Vector3 direction =
            target.transform.position - _firePoint.position;

        direction.y = 0f;
        direction.Normalize();

        Bullet newBullet = Instantiate(
            _bulletPrefab,
            _firePoint.position,
            Quaternion.identity
        );

        newBullet.Initialize(direction);
        Instantiate(_shootVFX, _firePoint.position, Quaternion.identity);
        AudioSource audioSource = AudioHelper.PlayClip2D(_shootSFX, .08f);
        audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
    }
}