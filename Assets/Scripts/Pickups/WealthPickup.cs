using UnityEngine;

public class WealthPickup : MonoBehaviour
{
    [SerializeField] private int value = 10;
    [SerializeField] private ParticleSystem pickupEffect;
    [SerializeField] private AudioSource pickupSound;
    [SerializeField] private Animator pickupAnimator;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerWealth playerWealth = other.GetComponent<PlayerWealth>();
            
            if (playerWealth != null)
            {
                playerWealth.AddWealth(value);
                
                // Play particle effect
                if (pickupEffect != null)
                {
                    ParticleSystem effect = Instantiate(pickupEffect, transform.position, Quaternion.identity);
                    effect.Play();
                }

                // Play sound
                if (pickupSound != null)
                {
                    pickupSound.Play();
                }
                
                // Play animation
                if (pickupAnimator != null)
                {
                    pickupAnimator.SetTrigger("Collect");
                }
                
                // Destroy after a short delay to allow effects to play
                Destroy(gameObject, 0.5f);
            }
        }
    }
}
