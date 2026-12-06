using UnityEngine;

public class MaxAmmoConsumable : Consumable
{
	public override void DisplayText()
	{
		consText.text = $"+{changeValue} Max Ammo";
	}
    
	public override void PickUp(GameObject player)
	{
		player.GetComponent<PlayerAttack>().ChangeMaxAmmo(changeValue);
		base.PickUp();
	}
}