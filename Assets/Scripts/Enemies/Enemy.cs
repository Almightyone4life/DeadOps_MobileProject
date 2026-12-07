using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 1;

    public Transform _target;
    private PlayerCharacter _player;
    private Rigidbody2D _rigidbody2D;
    private Vector3 direction;


    public void Initialize(PlayerCharacter player)
    {
        _player = player;
    }
    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        MoveTowardsPlayer();
    }
    private void MoveTowardsPlayer()
    {
        direction = (_player.transform.position - transform.position).normalized;
        _rigidbody2D.linearVelocity = new Vector2(direction.x, direction.y);
    }

}
