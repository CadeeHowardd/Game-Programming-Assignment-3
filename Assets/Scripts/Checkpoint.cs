
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private int sfxIndex = 3;
    [SerializeField] private GameObject checkpointOn;
    [SerializeField] private GameObject checkpointOff;
    [SerializeField] private ParticleSystem activationParticles;

    private bool hasBeenActivated = false;
    private GameController gameController;

    private void Awake()
    {
        gameController = FindObjectOfType<GameController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasBeenActivated)
        {
            hasBeenActivated = true;

            // Update checkpoint position in GameController
            gameController?.SetCheckpoint(transform.position);

            // Play audio
            AudioController.Instance?.PlaySFX(sfxIndex);

            // Toggle visuals
            if (checkpointOn != null) checkpointOn.SetActive(true);
            if (checkpointOff != null) checkpointOff.SetActive(false);

            // Play particles
            if (activationParticles != null) activationParticles.Play();
        }
    }
}