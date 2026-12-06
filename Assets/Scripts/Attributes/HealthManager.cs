using UnityEngine;
using System;
using System.Collections;

public class HealthManager : MonoBehaviour
{
    [SerializeField] private EnemyData data;
    [SerializeField] private int maxHealthField;
    [SerializeField] private int healthMax, healthCurrent;
    public int HealthMax => healthMax;
    public int HealthCurrent => healthCurrent;
    [SerializeField] private float invincibilityDuration;
    private float invincibleUntil;
    private bool isDead;

    // Fired once, right before this object is destroyed (e.g. GameMaster listens for the player's death)
    public event Action Died;

    public bool IsInvincible => Time.time < this.invincibleUntil;
    public int Health => healthCurrent;

    private void Start()
    {
        healthCurrent = healthMax = data != null ? (int) data.maxHealth : maxHealthField;
    }

    private SpriteRenderer sr;
    private Color originalColor;
    private Coroutine flashRoutine;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    void Update()
    {
        if (healthCurrent < 1 && !isDead)
        {
            isDead = true;
            Died?.Invoke();
            Destroy(gameObject);
            // TODO cue death animation
        }
    }
    public void ChangeMaxHealth(int amount)
    {
        healthMax = Mathf.RoundToInt(healthMax * (1 + amount / 100f));
        healthCurrent = healthMax;
    }

    public void TakeDamage(int amount)
    {
        if (IsInvincible) return;
        
        healthCurrent -= amount;
        invincibleUntil = Time.time + invincibilityDuration;

        if (sr != null)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(HitFlash());
        }
    }

    private IEnumerator HitFlash()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = originalColor;

        // flash character while i-frames are in effect
        while (IsInvincible)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.08f);
        }

        sr.enabled = true;
        flashRoutine = null;
    }
    
    public void ChangeInvincibilityDuration(float changeValue)
    {
        invincibilityDuration += changeValue;
        invincibilityDuration = Mathf.Min(1f, invincibilityDuration); // prevents i-frames longer than 1s
    }
}
