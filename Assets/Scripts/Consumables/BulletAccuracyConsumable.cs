using UnityEngine;

public class BulletAccuracyConsumable : Consumable
{
    public override void DisplayText()
    {
        consText.text = $"-{2 * -changeValue} degrees Bullet Spread";
    }
    public override void PickUp(GameObject player)
    {
        player.GetComponent<PlayerAttack>().ChangeBulletSpread(changeValue);
        base.PickUp();
    }
}
