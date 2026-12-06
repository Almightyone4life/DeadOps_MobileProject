using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData2_", menuName = "ScriptableObjects/WeaponData2")]
public class WeaponData2 : ScriptableObject
{
    [Header("Bomb")]
    [SerializeField] string _bombName;
    [SerializeField] Bomb _bombObject;
    [SerializeField] int _bombDamage = 50;
    [SerializeField] float _bombCooldown = 1;

    // => is shorthand for return value, but don't let them set
    public string BombName => _bombName;
    public int BomBDamage => _bombDamage;
    public Bomb Bomb => _bombObject;
    public float BombCooldown => _bombCooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
