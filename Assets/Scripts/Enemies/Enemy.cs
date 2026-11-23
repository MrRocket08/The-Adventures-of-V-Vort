using UnityEngine;
using System.Collections;
public abstract class Enemy : MonoBehaviour
{
    // fields
    protected float Health;
    protected int Defense;
    protected int Damage;
    protected int Knockback;
    protected float AttackCooldown;
    protected GameObject Player;
    protected Vector2 TargetPosition;
    public SpriteRenderer sp;
    public GameObject ps;

    // class methods
    public abstract void Attack();

    public void SubtractHealth(int amount)
    {
        Health -= (float) amount / Defense;

        StartCoroutine(DamageVisuals());

        if (Health <= 0)
        {
            // the following is particle generation code for later...
            // Instantiate(ps, transform.position, Quaternion.identity);

            Destroy(this.gameObject);
        }
    }
    private IEnumerator DamageVisuals()
    {
        sp.color = Color.red;

        yield return new WaitForSeconds(.1f);

        sp.color = Color.white;
    }
}
