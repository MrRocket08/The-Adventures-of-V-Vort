using UnityEngine;

public class BulletAccuracyConsumable : Consumable
{
    public float bulletSpreadChange;
    public override void PickUp(GameObject player)
    {
        player.GetComponent<PlayerAttack>().ChangeBulletSpread(bulletSpreadChange);
        base.PickUp();
    }
}
