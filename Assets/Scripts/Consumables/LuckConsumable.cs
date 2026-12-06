using UnityEngine;

public class LuckConsumable : Consumable
{
	public override void Start()
	{
		base.Start();
	}

	public override void DisplayText()
	{
		consText.text = $"+{changeValue} Luck";
	}
    
	public override void PickUp(GameObject player)
	{
		player.GetComponent<PlayerAttack>().ChangeLuck(changeValue);
		base.PickUp();
	}
}