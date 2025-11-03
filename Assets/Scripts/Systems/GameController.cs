using UnityEngine;

public class GameController : MonoBehaviour
{
    private Vector3 currentCheckpoint;
    private GameObject player;
    
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        currentCheckpoint = player.transform.position;
    }
    
    public void SetCheckpoint(Vector3 checkpointPosition)
    {
        currentCheckpoint = checkpointPosition;
        Debug.Log("Checkpoint set at: " + currentCheckpoint);
    }
    
    public void RespawnPlayer()
    {
        if (player != null)
        {
            CharacterController controller = player.GetComponent<CharacterController>();
            
            // Disable character controller to move player
            if (controller != null)
            {
                controller.enabled = false;
            }
            
            player.transform.position = currentCheckpoint;
            
            // Re-enable character controller
            if (controller != null)
            {
                controller.enabled = true;
            }
            
            // Reset player health
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.SetHealth(playerHealth.MaxHealth);
            }
        }
    }
}
