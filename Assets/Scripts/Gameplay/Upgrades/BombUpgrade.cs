using UnityEngine;

public class BombUpgrade : IUpgrade
{
    private string _bombName = "Bomb";
    private float _cdDecreaseValue = .5f;
    private WeaponData _weaponData;

    public BombUpgrade(WeaponData weaponData)
    {
        _weaponData = weaponData;
    }
    public void Upgrade(PlayerCharacter playerCharacter)
    {
        // search for existing magic wand
        WeaponSystem[] weaponSystems = playerCharacter.GetComponents<WeaponSystem>();
        foreach (WeaponSystem weaponSystem in weaponSystems)
        {
            // if it already exists, upgrade it
            if (weaponSystem.Name == _bombName)
            {
                weaponSystem.DecreaseBombCooldown(_cdDecreaseValue);
                return;
            }
        }
        // if not found, add one
        playerCharacter.CreateWeapon(_weaponData);
    }
}
