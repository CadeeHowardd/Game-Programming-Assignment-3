using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    
    public event Action OnTakeDamage;
    public event Action OnDie;
    public event Action<int> OnHealthChanged;
    
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => currentHealth <= 0;
    
    private void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth);
    }
    
    public void TakeDamage(int damage)
    {
        if (IsDead) return;
        
        currentHealth = Mathf.Max(currentHealth - damage, 0);
        OnTakeDamage?.Invoke();
        OnHealthChanged?.Invoke(currentHealth);
        
        if (currentHealth == 0)
        {
            OnDie?.Invoke();
        }
    }
    
    public void Heal(int amount)
    {
        if (IsDead) return;
        
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(currentHealth);
    }
    
    public void SetHealth(int newHealth)
    {
        currentHealth = Mathf.Clamp(newHealth, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth);
        
        if (currentHealth == 0 && !IsDead)
        {
            OnDie?.Invoke();
        }
    }
}
