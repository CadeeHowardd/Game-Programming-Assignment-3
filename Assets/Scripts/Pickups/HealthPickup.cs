using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 25;
    [SerializeField] private bool isDamageItem = false;
    [SerializeField] private ParticleSystem pickupEffect;
    [SerializeField] private AudioSource pickupSound;
    [SerializeField] private float respawnTime = 0f; // 0 = no respawn
    
    private Collider pickupCollider;
    private MeshRenderer meshRenderer;
    
    void Start()
    {
        pickupCollider = GetComponent<Collider>();
        meshRenderer = GetComponent<MeshRenderer>();
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            
            if (playerHealth != null)
            {
                if (isDamageItem)
                {
                    playerHealth.TakeDamage(healAmount);
                }
                else
                {
                    playerHealth.Heal(healAmount);
                }
                
                // Play effects
                if (pickupEffect != null)
                {
                    ParticleSystem effect = Instantiate(pickupEffect, transform.position, Quaternion.identity);
                    effect.Play();
                }
                
                if (pickupSound != null)
                {
                    pickupSound.Play();
                }
                
                // Handle respawn or destroy
                if (respawnTime > 0)
                {
                    StartCoroutine(RespawnItem());
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }
    }
    
    System.Collections.IEnumerator RespawnItem()
    {
        pickupCollider.enabled = false;
        meshRenderer.enabled = false;
        
        yield return new WaitForSeconds(respawnTime);
        
        pickupCollider.enabled = true;
        meshRenderer.enabled = true;
    }
}
