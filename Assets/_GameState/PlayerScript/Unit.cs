using UnityEngine;

public class Unit : MonoBehaviour
{
    [Header("Unit Settings")]
    [SerializeField] protected int _maxHealth = 100;
    [SerializeField] public AudioClip _hurtSFX;
    [SerializeField] public AudioClip _dieSFX;

    protected int _currentHealth;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;

    protected virtual void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public virtual void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        AudioSource audioSource = AudioHelper.PlayClip2D(_hurtSFX, .8f);
        audioSource.pitch = UnityEngine.Random.Range(.5f, 1);

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}