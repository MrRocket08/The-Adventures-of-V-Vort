using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public float healthCurrent;
    public float healthMax;

    void Update()
    {
        if (healthCurrent <= 0)
        {
            Destroy(gameObject);
            // TODO cue death animation
        }
    }

    public float GetHealth()
    {
        return healthCurrent;
    }

    public void AddHealth(float amount)
    {
        healthCurrent += amount;
        healthCurrent %= healthMax;
    }

    public void TakeDamage(float amount)
    {
        healthCurrent -= amount;
    }
}
