using UnityEngine;

public class HealthConsumable : Consumable
{
    public float healAmount;
    public override void PickUp(GameObject player)
    {
        player.GetComponent<HealthManager>().AddHealth(healAmount);
        base.PickUp(player);
    }
}
