using System.Data.Common;
using Unity.VisualScripting;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    [SerializeField] private EnemyData data;
    [SerializeField] private int maxHealthField;
    private int healthMax, healthCurrent;
    public int Health => healthCurrent;

    private void Start()
    {
        healthCurrent = healthMax = data != null ? (int) data.maxHealth : maxHealthField;
    }

    void Update()
    {
        if (healthCurrent < 1)
        {
            Destroy(gameObject);
            // TODO cue death animation
        }
    }

    public void AddHealth(int amount)
    {
        healthCurrent = Mathf.Min(healthCurrent + amount, healthMax);
    }

    public void TakeDamage(int amount)
    {
        healthCurrent -= amount;
    }
}
