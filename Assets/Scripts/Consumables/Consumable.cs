using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class Consumable : MonoBehaviour
{
    public Sprite sprite;
    public int rarity;
    [SerializeField] protected float activationRange = 1f;
    [SerializeField] protected float changeValueMin;
    [SerializeField] protected float changeValueMax;
    [SerializeField] protected int changeValue;
    
    [SerializeField] protected GameObject player;
    [SerializeField] protected PlayerAttack pa;
    [SerializeField] protected PlayerMovement pm;
    [SerializeField] protected HealthManager hm;

    [SerializeField] protected Canvas consCanvas;
    [SerializeField] protected TMP_Text consText;
    
    private float distToPlayer => Vector2.Distance(player.transform.position, transform.position);

    virtual public void Start()
    {
        changeValue = Mathf.RoundToInt(Random.Range(changeValueMin, changeValueMax));
    }
    
    void Update()
    {
        if (distToPlayer <= activationRange)
        {
            consCanvas.enabled = true;
        }
        else
        {
            consCanvas.enabled = false;
        }
    }
    
    void OnTriggerEnter2D(Collider2D collision)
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
