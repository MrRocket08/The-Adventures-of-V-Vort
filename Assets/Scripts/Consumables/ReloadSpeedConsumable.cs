using UnityEngine;

public class ReloadSpeedConsumable : Consumable
{

	public override void DisplayText()
	{
		consText.text = "-0.1 seconds Reload Duration";
	}
    
	public override void PickUp(GameObject player)
	{
		player.GetComponent<PlayerAttack>().ChangeReloadSpeed(0.1f);
		base.PickUp();
	}
}