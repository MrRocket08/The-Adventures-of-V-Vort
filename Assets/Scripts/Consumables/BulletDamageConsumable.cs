using UnityEngine;

public class BulletDamageConsumable : Consumable
{
    public override void Start()
    {
        base.Start();
        changeValue += pa.Luck;
    }

    public override void DisplayText()
    {
        int gain = Mathf.RoundToInt(pa.BulletDamage * (1 + changeValue / 100f) - pa.BulletDamage);
        consText.text = $"+{changeValue}% (+{gain}) Bullet Damage";
    }
    
    public override void PickUp(GameObject player)
    {
        player.GetComponent<PlayerAttack>().ChangeBulletDamage(changeValue);
        base.PickUp();
    }
}
