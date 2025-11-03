using UnityEngine;

public class ForceReceiver : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [SerializeField] private float drag = 0.3f;
    [SerializeField] private float gravity = -30f;  // Increased for more realistic gravity
    
    private Vector3 dampingVelocity;
    private Vector3 impact;
    private float verticalVelocity;
    
    public Vector3 Movement => impact + Vector3.up * verticalVelocity;
    
    private void Update()
    {
        // Apply gravity
        if (verticalVelocity < 0f && controller.isGrounded)
        {
            verticalVelocity = Physics.gravity.y * Time.deltaTime;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        
        // Apply drag to impact forces
        if (impact.sqrMagnitude > 0.2f * 0.2f)
        {
            impact = Vector3.SmoothDamp(impact, Vector3.zero, ref dampingVelocity, drag);
        }
        else
        {
            impact = Vector3.zero;
        }
    }
    
    public void AddForce(Vector3 force)
    {
        impact += force;
    }
    
    public void Jump(float jumpForce)
    {
        verticalVelocity = jumpForce;
    }
    
    public void Reset()
    {
        impact = Vector3.zero;
        verticalVelocity = 0f;
    }
}