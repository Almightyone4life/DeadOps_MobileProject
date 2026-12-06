using System;
using UnityEngine;

public class SpawnOnDeath : MonoBehaviour
{
    [SerializeField] private GameObject _prefabToSpawn;
    [SerializeField] private Health _healthToWatch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private void OnEnable()
    {
        // if we have a health component to watch, subscribe to its OnDeath event
        // to the OnKill event
        if (_healthToWatch != null)
            _healthToWatch.OnKilled?.AddListener(Spawn);
    }

    private void OnDisable()
    {
        //remove Callback from Onkilled event
        if (_healthToWatch != null)
            _healthToWatch.OnKilled?.RemoveListener(Spawn);
    }

    public void Spawn()
    {
        if(_prefabToSpawn != null)
        {
            Instantiate(_prefabToSpawn,
                transform.position, Quaternion.identity);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
