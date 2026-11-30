using UnityEngine;

public class Damage : MonoBehaviour
{
    public float damageAmount;
    private HealthManager healthManager;

    void OnEnable()
    {
        healthManager = GetComponent<HealthManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            collision.gameObject.GetComponent<HealthManager>().TakeDamage(damageAmount);
        }
        healthManager.TakeDamage(healthManager.healthCurrent);
    }
}
