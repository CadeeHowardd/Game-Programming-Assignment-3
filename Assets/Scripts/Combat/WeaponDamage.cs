using System.Collections.Generic;
using UnityEngine;

public class WeaponDamage : MonoBehaviour
{
    [SerializeField] private Collider weaponCollider;
    [SerializeField] private int damage = 10;
    [SerializeField] private float knockback = 1f;
    
    // Track who we've hit to avoid hitting same enemy multiple times
    private List<Collider> alreadyHit = new List<Collider>();
    
    private void OnEnable()
    {
        alreadyHit.Clear();
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (alreadyHit.Contains(other)) return;
        
        // Don't hit ourselves
        if (other.transform.IsChildOf(transform.root) || transform.IsChildOf(other.transform))
            return;
        
        alreadyHit.Add(other);
        
        // Apply damage if target has Health component
        if (other.TryGetComponent<Health>(out Health health))
        {
            health.TakeDamage(damage);
        }
        
        // Apply knockback force
        if (other.TryGetComponent<ForceReceiver>(out ForceReceiver forceReceiver))
        {
            Vector3 direction = (other.transform.position - transform.position).normalized;
            direction.y = 0;
            forceReceiver.AddForce(direction * knockback);
        }
    }
    
    public void SetAttackData(int damageAmount, float knockbackAmount)
    {
        damage = damageAmount;
        knockback = knockbackAmount;
    }
    
    public void EnableWeapon()
    {
        if (weaponCollider != null)
        {
            weaponCollider.enabled = true;
            alreadyHit.Clear();
        }
    }
    
    public void DisableWeapon()
    {
        if (weaponCollider != null)
        {
            weaponCollider.enabled = false;
        }
    }
}