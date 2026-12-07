using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 1;

    [SerializeField] private Transform _target;
    private PlayerCharacter _player;
    private Rigidbody _rigidbody;
    private Vector3 direction;


    public void Initialize(PlayerCharacter player)
    {
        _player = player;
        if (_target == null)
        {
            _target = player.transform;
        }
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
        Vector3 direction = _target.position - transform.position;
        direction.y = 0f;
        direction.Normalize();

        Vector3 newPosition = _rigidbody.position + direction * _moveSpeed * Time.fixedDeltaTime;

        _rigidbody.MovePosition(newPosition);
    }

}
