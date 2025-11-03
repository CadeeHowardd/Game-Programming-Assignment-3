using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private GameObject checkpointOff;
    [SerializeField] private GameObject checkpointOn;
    [SerializeField] private ParticleSystem activationParticles;
    [SerializeField] private Animator checkpointAnimator;
    
    private bool isActivated = false;
    private GameController gameController;
    
    void Start()
    {
        gameController = FindObjectOfType<GameController>();
        
        if (checkpointOff != null) checkpointOff.SetActive(true);
        if (checkpointOn != null) checkpointOn.SetActive(false);
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (isActivated) return;
        
        if (other.CompareTag("Player"))
        {
            ActivateCheckpoint();
        }
    }
    
    void ActivateCheckpoint()
    {
        isActivated = true;
        
        // Visual feedback
        if (checkpointOff != null) checkpointOff.SetActive(false);
        if (checkpointOn != null) checkpointOn.SetActive(true);
        
        // Play particle effect
        if (activationParticles != null)
        {
            if(!activationParticles.gameObject.activeInHierarchy)
            {
                activationParticles.gameObject.SetActive(true);
            }
            activationParticles.Play();
        }
        
        // Play animation
        if (checkpointAnimator != null)
        {
            checkpointAnimator.SetTrigger("Activate");
        }
        
        // Report to GameController
        if (gameController != null)
        {
            gameController.SetCheckpoint(transform.position);
        }
    }
}
