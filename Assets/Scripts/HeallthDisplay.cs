using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HeallthDisplay : MonoBehaviour
{
    
    [SerializeField] private TextMeshProUGUI HealthText;
    [SerializeField] private Slider healthBar;



    public void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        if (currentHealth <= 0) { healthBar.value = 0; }
        healthBar.value = ((float)currentHealth) / ((float)maxHealth);
        HealthText.text = currentHealth.ToString();
        
        if (currentHealth <= 0) { SceneManager.LoadScene("Menu"); }
    }
}
