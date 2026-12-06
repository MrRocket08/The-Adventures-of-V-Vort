using UnityEngine;

public class SpeedConsumable : Consumable
{
    public override void Start()
    {
        base.Start();
        changeValue += pa.Luck;
    }

    public override void DisplayText()
    {
        int gain = Mathf.RoundToInt(pm.maxSpeed * (1 + changeValue / 100f) - pm.maxSpeed);
        consText.text = $"+{changeValue}% (+{gain}) Max Speed";
    }
    public override void PickUp(GameObject player)
    {
        float speedMult = 1 + changeValue / 100f;
        player.GetComponent<PlayerMovement>().maxSpeed *= speedMult;
        base.PickUp();
    }
}
