using UnityEngine;

public class SpeedConsumable : Consumable
{
    public int speedPercentIncrease;
    
    public override void Start()
    {
        base.Start();
        consText.text = $"+{changeValue}% (+{hm.HealthMax * (1 + changeValue / 100f) - hm.HealthMax}) Max Health";
    }
    public override void PickUp(GameObject player)
    {
        float speedMult = 1 + speedPercentIncrease / 100f;
        player.GetComponent<PlayerMovement>().maxSpeed *= speedMult;
        base.PickUp();
    }
}
