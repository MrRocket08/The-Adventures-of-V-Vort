using UnityEngine;

public class BulletDamageConsumable : Consumable
{
    public int bulletDamageChange;
    public override void PickUp(GameObject player)
    {
        player.GetComponent<PlayerAttack>().ChangeBulletDamage(bulletDamageChange);
        base.PickUp();
    }
}
