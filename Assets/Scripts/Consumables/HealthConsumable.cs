using UnityEngine;

public class HealthConsumable : Consumable
{
    public int healAmount;
    public override void PickUp(GameObject player)
    {
        player.GetComponent<HealthManager>().AddHealth(healAmount);
        base.PickUp();
    }
}
