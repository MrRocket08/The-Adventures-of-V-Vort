using UnityEngine;

public class BulletSpeedConsumable : Consumable
{
	public override void Start()
	{
		base.Start();
		changeValue += pa.Luck;
	}

	public override void DisplayText()
	{
		int gain = Mathf.RoundToInt(pa.BulletSpeed * (1 + changeValue / 100f) - pa.BulletSpeed);
		consText.text = $"+{changeValue}% (+{gain}) Bullet Speed";
	}
    
	public override void PickUp(GameObject player)
	{
		player.GetComponent<PlayerAttack>().ChangeBulletSpread(changeValue);
		base.PickUp();
	}
}