using UnityEngine;

public class SpeedConsumable : Consumable
{
    public int speedPercentIncrease;
    public override void PickUp(GameObject player)
    {
        float speedMult = 1 + speedPercentIncrease / 100f;
        player.GetComponent<PlayerMovement>().maxSpeed *= speedMult;
        base.PickUp();
    }
}
