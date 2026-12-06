using UnityEngine;

public class InvincibilityDurationConsumable : Consumable
{

	public override void DisplayText()
	{
		consText.text = "+0.1 seconds Invincibility after hit";
	}
    
	public override void PickUp(GameObject player)
	{
		player.GetComponent<HealthManager>().ChangeInvincibilityDuration(0.1f);
		base.PickUp();
	}
}