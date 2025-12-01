using UnityEngine;

public class WealthPickup : MonoBehaviour
{
    [SerializeField] private int wealthAmount = 10;
    [SerializeField] private int sfxIndex = 2;
    [SerializeField] private ParticleSystem pickupParticles;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerWealth wealth = other.GetComponent<PlayerWealth>();
            if (wealth != null)
            {
                wealth.AddWealth(wealthAmount);
                AudioController.Instance?.PlaySFX(sfxIndex);
                
            }

            if (pickupParticles != null)
            {
                pickupParticles.transform.parent = null; // detach so they survive
                pickupParticles.Play();

                // Destroy particle object after its lifetime
                Destroy(pickupParticles.gameObject, pickupParticles.main.duration);
            }

            Destroy(gameObject);

        }
    }
}


