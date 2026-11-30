using UnityEngine;

public class Damage : MonoBehaviour
{
    public int damageAmount;
    private HealthManager healthManager;

    void OnEnable()
    {
        healthManager = GetComponent<HealthManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            return;
        }
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            collision.gameObject.GetComponent<HealthManager>().TakeDamage(damageAmount);
        }
        healthManager.TakeDamage(healthManager.healthCurrent);
    }
}
