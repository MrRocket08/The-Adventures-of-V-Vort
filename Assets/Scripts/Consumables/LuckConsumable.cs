using UnityEngine;

public class LuckConsumable : Consumable
{

	public override void DisplayText()
	{
		consText.text = "+1 Luck";
	}
    
	public override void PickUp(GameObject player)
	{
		player.GetComponent<PlayerAttack>().ChangeLuck(1);
		base.PickUp();
	}
}