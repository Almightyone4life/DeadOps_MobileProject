using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] private int _damage = 50;
    [SerializeField] private float _explosionRadius = 2f;
    [SerializeField] private float _fuseTime = 2f;

    private void Start()
    {
        Invoke(nameof(Explode), _fuseTime);
    }

    private void Explode()
    {
        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(
            transform.position,
            _explosionRadius
        );

        foreach (Collider2D objectInRange in objectsInRange)
        {
            Health health = objectInRange.GetComponent<Health>();

            if (health != null)
            {
                health.TakeDamage(_damage);
            }
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, _explosionRadius);
    }
}
