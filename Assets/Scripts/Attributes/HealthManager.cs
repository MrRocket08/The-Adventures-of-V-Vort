using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public int healthCurrent;
    public int healthMax;

    void Update()
    {
        if (healthCurrent < 1)
        {
            Destroy(gameObject);
            // TODO cue death animation
        }
    }

    public int GetHealth()
    {
        return healthCurrent;
    }

    public void AddHealth(int amount)
    {
        healthCurrent += amount;
        healthCurrent = Mathf.Min(healthCurrent + amount, healthMax);
    }

    public void TakeDamage(int amount)
    {
        healthCurrent -= amount;
    }
}
