using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class Consumable : MonoBehaviour
{
    public int rarity;
    protected float activationRange = 4f;
    [SerializeField] protected float changeValueMin;
    [SerializeField] protected float changeValueMax;
    protected int changeValue;
    
    protected GameObject player;
    protected PlayerAttack pa;
    protected PlayerMovement pm;
    protected HealthManager hm;

    protected Canvas consCanvas;
    protected TMP_Text consText;
    
    private float distToPlayer => Vector2.Distance(player.transform.position, transform.position);

    protected virtual void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        pa = player.GetComponent<PlayerAttack>();
        pm = player.GetComponent<PlayerMovement>();
        hm = player.GetComponent<HealthManager>();

        consCanvas = GetComponentInChildren<Canvas>(true);
        consText = consCanvas.GetComponentInChildren<TMP_Text>();
    }
    
    public virtual void Start()
    {
        consCanvas.enabled = false;
        changeValue = Mathf.RoundToInt(Random.Range(changeValueMin, changeValueMax));
    }
    
    // show info if player close enough
    void Update()
    {
        if (distToPlayer <= activationRange)
        {
            consCanvas.enabled = true;
            DisplayText();
        }
        else
        {
            consCanvas.enabled = false;
        }
    }
    
    // derived classes inherit so they can display their unique text
    virtual public void DisplayText()
    {}
    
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
