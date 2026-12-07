using System;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public event Action<float, float> OnHealthChanged = delegate { };
    [SerializeField] private int _currentHealth = 100;
    [SerializeField] private int _healthMax = 100;
    [SerializeField] AudioClip _hurtSFX;
    [SerializeField] AudioClip _deathSFX;

    [SerializeField] private ParticleSystem _deathBurst;

    private bool _isDead = false;

    public UnityEvent OnKilled;

    public void IncreaseMaxHealth(int amount)
    {
        _healthMax += amount;
        _currentHealth += amount;
        Debug.Log("Max Health: " + _healthMax);
    }

    public void IncreaseHealth(int amount)
    {
        _currentHealth += amount;
        //make sure we within valid health range
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _healthMax);
        Debug.Log("New Health: " + _currentHealth);
        OnHealthChanged.Invoke(_currentHealth, _healthMax);
    }
    public void TakeDamage(int amount)
    {
        _currentHealth -= amount;
        if (_hurtSFX != null)
        {
            AudioSource audioSource = AudioHelper.PlayClip2D(_hurtSFX, .4f);
            audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
            OnHealthChanged.Invoke(_currentHealth, _healthMax);
        }
        // check if dead
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Kill();
        }
    }

    public void Kill()
    {
        if (_isDead)
            return;

        _isDead = true;
        if (_deathSFX != null)
        {
            AudioSource audioSource = AudioHelper.PlayClip2D(_deathSFX, 1);
            audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
            OnHealthChanged.Invoke(_currentHealth, _healthMax);
        }
        OnKilled.Invoke();

        if (_deathBurst != null)
        {
            Instantiate(_deathBurst, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}