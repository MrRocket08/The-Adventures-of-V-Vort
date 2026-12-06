using UnityEngine;

public class HealthConsumable : Consumable
{
    public override void Start()
    {
        base.Start();
        changeValue += pa.Luck;
        consText.text = $"+{changeValue}% (+{hm.HealthMax * (1 + changeValue / 100f) - hm.HealthMax}) Max Health";
    }
    public override void PickUp(GameObject player)
    {
        player.GetComponent<HealthManager>().ChangeMaxHealth(changeValue);
        base.PickUp();
    }
}
