using UnityEngine;

public class BulletDamageConsumable : Consumable
{
    public int percentDamageChange;
    public override void PickUp(GameObject player)
    {
        player.GetComponent<PlayerAttack>().ChangeBulletDamage(percentDamageChange);
        base.PickUp();
    }
}
