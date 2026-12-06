using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]

public class DamageOnOverlap : MonoBehaviour
{
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _damageFrequency = .2f;
    private Collider _triggerCollider;

    private void Awake()
    {
        // ensure we have a Collider and that it's a trigger
        _triggerCollider = GetComponent<Collider>();
        _triggerCollider.isTrigger = true;
    }
    private void OnTriggerEnter(Collider collision)
    {
        // more performant than GetComponent
        if (collision.TryGetComponent(out Health health))
        {
            health.TakeDamage(_damage);
            Debug.Log("Attack!");
            // dsiable trigger to top next attack
            _triggerCollider.enabled = false;
            // call method after delay
            Invoke(nameof(ReadyAttack), _damageFrequency);
        }
    }

    private void ReadyAttack()
    {
        _triggerCollider.enabled = true;
    }
}
