using Unity.VisualScripting;
using UnityEngine;

public abstract class Consumable : MonoBehaviour
{
    public Sprite sprite;
    public int rarity;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            PickUp(collision.gameObject);
        }
    }

    virtual public void PickUp(GameObject player = null)
    {
        Destroy(gameObject);
    }
}
