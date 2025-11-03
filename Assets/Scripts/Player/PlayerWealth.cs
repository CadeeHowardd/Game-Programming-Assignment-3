using System;
using UnityEngine;

public class PlayerWealth : MonoBehaviour
{
    [SerializeField] private int currentWealth = 0;
    
    public event Action<int> OnWealthChanged;
    
    public int CurrentWealth => currentWealth;
    
    public void AddWealth(int amount)
    {
        currentWealth += amount;
        OnWealthChanged?.Invoke(currentWealth);
    }
    
    public void RemoveWealth(int amount)
    {
        currentWealth = Mathf.Max(0, currentWealth - amount);
        OnWealthChanged?.Invoke(currentWealth);
    }
    
    public bool CanAfford(int amount)
    {
        return currentWealth >= amount;
    }
}
