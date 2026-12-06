using Unity.VisualScripting;
using UnityEngine;

public abstract class PickUp : MonoBehaviour
{
    [Header("Pickup Effects")]
    [SerializeField] private ParticleSystem _pickupParticles;
    [SerializeField] AudioClip _pickUpSFX;


    protected abstract void Collect(PlayerCharacter playerCharacter);
    private void OnTriggerEnter2D(Collider2D otherCollision)
    {
        if (otherCollision.TryGetComponent
            (out PlayerCharacter playerCharacter))
        {
            //play sounds
            AudioSource audioSource = AudioHelper.PlayClip2D(_pickUpSFX, 1);
            audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
            //play particle effects
            if (_pickupParticles != null)
            {
                Instantiate(_pickupParticles, transform.position, Quaternion.identity);
            }

            Collect(playerCharacter);
            Destroy(this.gameObject);
        }
    }
}
