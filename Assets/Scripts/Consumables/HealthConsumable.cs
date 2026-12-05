using UnityEngine;

public class HealthConsumable : Consumable
{
    public int percentHealthChange;
    public override void PickUp(GameObject player)
    {
        player.GetComponent<HealthManager>().ChangeMaxHealth(percentHealthChange);
        base.PickUp();
    }
}
