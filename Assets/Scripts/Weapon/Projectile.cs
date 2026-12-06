using UnityEditor.Experimental.GraphView;
using UnityEngine;
//using UnityEngine.TestTools.Utils;

public class Projectile : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] AudioClip _weaponFireSFX;
    private int _damage = 5;
    private float _moveSpeed = 2;
    private Vector2 _direction = Vector2.zero;
    public void Spawn(Vector2 direction, int damage)
    {
        _direction = direction.normalized;
        _damage = damage;
        AudioSource audioSource = AudioHelper.PlayClip2D(_weaponFireSFX, 1);
        audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
    }


    public void FixedUpdate()
    {
        // move in forward direction
        Vector2 offsetPos = _direction * _moveSpeed * Time.deltaTime;
        //add offset to current position
        _rb.MovePosition(_rb.position + offsetPos);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        // check if enemy
        // apply damage
        // play hit sound
        // destroy projectile
        if (collision.TryGetComponent(out Health health))
        {
            health.TakeDamage(_damage);
            Debug.Log("Weapon Damage: " + _damage);
            Destroy(gameObject);
        }

    }

    // Update is called once per frame
    void Update()
    {

    }
}
