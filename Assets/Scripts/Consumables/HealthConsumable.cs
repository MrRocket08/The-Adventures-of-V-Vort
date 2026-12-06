using UnityEngine;

public class HealthConsumable : Consumable
{
    public override void Start()
    {
        base.Start();
        changeValue += pa.Luck;
    }

    public override void DisplayText()
    {
        int gain = Mathf.RoundToInt(hm.HealthMax * (1 + changeValue / 100f) - hm.HealthMax);
        consText.text = $"+{changeValue}% (+{gain}) Max Health";
    }
    
    
    public override void PickUp(GameObject player)
    {
        player.GetComponent<HealthManager>().ChangeMaxHealth(changeValue);
        base.PickUp();
    }
}
