using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 1;
    
    private PlayerCharacter _player;
    private Rigidbody _rigidbody;

    public void Initialize(PlayerCharacter player)
    {
        _player = player;
    }
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        MoveTowardsPlayer();
    }
    private void MoveTowardsPlayer()
    {
        if (_player == null) return;
        // get direction from player
        Vector2 direction = (_player.transform.position - transform.position).normalized;
        direction.Normalize();
        // calculate target position offset
        // Vector2 offsetPos = direction * _moveSpeed * Time.deltaTime;
        // add offset to current (local)
        //_rigidbody.MovePosition(_rigidbody.position + (Vector3)offsetPos);
        transform.position = Vector2.MoveTowards(transform.position, _player.transform.position, _moveSpeed * Time.deltaTime);
    }
    
}
