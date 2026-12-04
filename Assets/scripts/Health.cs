using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField]
    private Slider healthSlider;
    [SerializeField]
    private UnityEvent onDeath;
    [SerializeField]
    private UnityEvent onTakeDamage;
    [SerializeField]
    private LoseHealthEvent[] loseHealthEvents;
    private float currentHealth;
    private float maxHealth;
    public void SetMaxHealth(float health)
    {
        maxHealth = health;
    }
    public void Initialize()
    {
        InitializeLoseHealthEvents();
        currentHealth = maxHealth;
        UpdateHealthSlider();
    }

    public void TakeDamege(float damage)
    {
        currentHealth -= damage;
        if(currentHealth <=0)
        {
            currentHealth = 0;
            onDeath?.Invoke();
        }
        else
        {
            onTakeDamage?.Invoke();
        }
        UpdateHealthSlider();
        CheckLoseHealthEvents();
    }

    private void UpdateHealthSlider()
    {
        if(healthSlider == null) return;
        healthSlider.value = currentHealth / maxHealth;
    }

    private void InitializeLoseHealthEvents()
    {
        foreach (var loseHealthEvent in loseHealthEvents)
        {
            loseHealthEvent.hasTriggered = false;
        }
    }

    private void CheckLoseHealthEvents()
    {
        foreach (var loseHealthEvent in loseHealthEvents)
        {
            if(!loseHealthEvent.hasTriggered && currentHealth / maxHealth <= loseHealthEvent.healthPercentage)
            {
                loseHealthEvent.hasTriggered = true;
                loseHealthEvent.onLoseHealth?.Invoke();
            }
        }
    }
}

[System.Serializable]
public class LoseHealthEvent
{
    [Range(0, 1f)]

    public float healthPercentage;
    public UnityEvent onLoseHealth;
    [HideInInspector]
    public bool hasTriggered;
}
