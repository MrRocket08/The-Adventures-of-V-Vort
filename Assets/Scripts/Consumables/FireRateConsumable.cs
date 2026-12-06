using UnityEngine;

public class FireRateConsumable : Consumable
{

	public override void DisplayText()
	{
		consText.text = $"+{changeValue} Fire Rate";
	}
    
	public override void PickUp(GameObject player)
	{
		player.GetComponent<PlayerAttack>().ChangeFireRate(changeValue);
		base.PickUp();
	}
}