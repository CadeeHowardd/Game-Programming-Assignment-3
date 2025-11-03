using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TextMeshProUGUI healthText;
    
    [Header("Wealth UI")]
    [SerializeField] private TextMeshProUGUI wealthText;
    
    private Health playerHealth;
    private PlayerWealth playerWealth;
    
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
            playerWealth = player.GetComponent<PlayerWealth>();
            
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged += UpdateHealthUI;
                UpdateHealthUI(playerHealth.CurrentHealth);
            }
            
            if (playerWealth != null)
            {
                playerWealth.OnWealthChanged += UpdateWealthUI;
                UpdateWealthUI(playerWealth.CurrentWealth);
            }
        }
    }
    
    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthUI;
        }
        
        if (playerWealth != null)
        {
            playerWealth.OnWealthChanged -= UpdateWealthUI;
        }
    }
    
    private void UpdateHealthUI(int currentHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = playerHealth.MaxHealth;
            healthSlider.value = currentHealth;
        }
        
        if (healthText != null)
        {
            healthText.text = $"Health: {currentHealth}/{playerHealth.MaxHealth}";
        }
    }
    
    private void UpdateWealthUI(int currentWealth)
    {
        if (wealthText != null)
        {
            wealthText.text = $"Wealth: {currentWealth}";
        }
    }
}
