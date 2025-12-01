/*using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 20;
    [SerializeField] private int sfxIndex = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Health health = other.GetComponent<Health>();
            if (health != null)
            {
                health.Heal(healAmount);
                AudioController.Instance?.PlaySFX(sfxIndex);
                Destroy(gameObject);
            }
        }
    }
}*/

using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 20;
    [SerializeField] private int sfxIndex = 1;
    [SerializeField] private ParticleSystem pickupParticles;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Health health = other.GetComponent<Health>();
            if (health != null)
            {
                health.Heal(healAmount);
                AudioController.Instance?.PlaySFX(sfxIndex);

                // Play particles
                if (pickupParticles != null)
                {
                    pickupParticles.transform.parent = null; // detach
                    pickupParticles.Play();
                    Destroy(pickupParticles.gameObject, pickupParticles.main.duration);
                }

                Destroy(gameObject);
            }
        }
    }
}