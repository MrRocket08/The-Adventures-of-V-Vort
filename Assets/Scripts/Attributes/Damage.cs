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
        if (collision.isTrigger) return;
        
        // if a player's attack hits the player, no damage
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player") && !gameObject.CompareTag("EnemyAttack"))
        {
            return;
        }
        // if an enemy attack hits an enemy, no damage
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy") && gameObject.CompareTag("EnemyAttack"))
        {
            return;
        }

        // if the collided-with object has health, then damage it
        if (collision.gameObject.TryGetComponent(out HealthManager hm))
        {
            if (hm.IsInvincible) return;
            
            hm.TakeDamage(damageAmount);
            // destroy this bullet
            healthManager.TakeDamage(healthManager.Health);
        }
        
        // if the bullet collides with walls and it can't pass through, destroy it
        if (collision.gameObject.layer == LayerMask.NameToLayer("Terrain") && gameObject.layer != LayerMask.NameToLayer("Transient"))
        {
            healthManager.TakeDamage(healthManager.Health);
        }
    }
}
