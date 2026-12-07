using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed = 15f;
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _lifeTime = 3f;


    private Vector3 _direction;

    public void Initialize(Vector3 direction)
    {
        _direction = direction.normalized;

        Destroy(gameObject, _lifeTime);
    }

    private void Update()
    {
        transform.position +=
            _direction * _speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        Zombie zombie = other.GetComponentInParent<Zombie>();

        if (zombie != null)
        {

            zombie.TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}
