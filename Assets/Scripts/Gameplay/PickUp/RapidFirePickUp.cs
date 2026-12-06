using UnityEngine;

public class RapidFirePickup : PickUp
{
    [Header("Rapid Fire")]
    [SerializeField] private float _rapidFireCooldown = 0.1f;
    [SerializeField] private float _rapidFireDuration = 5f;

    protected override void Collect(PlayerCharacter playerCharacter)
    {
        WeaponSystem weapon =
            playerCharacter.GetComponentInChildren<WeaponSystem>();

        if (weapon == null)
        {
            Debug.LogWarning("No WeaponSystem found on player!");
            return;
        }

        weapon.ActivateRapidFire(_rapidFireDuration, _rapidFireCooldown);

        Destroy(gameObject);
    }
}
