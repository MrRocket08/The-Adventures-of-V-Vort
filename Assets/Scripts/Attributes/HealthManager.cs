using System.Data.Common;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class HealthManager : MonoBehaviour
{
    [SerializeField] private EnemyData data;
    [SerializeField] private int maxHealthField;
    private int healthMax, healthCurrent;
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
        if (healthCurrent < 1)
        {
            Destroy(gameObject);
            // TODO cue death animation
        }
    }

    public void AddHealth(int amount)
    {
        healthCurrent = Mathf.Min(healthCurrent + amount, healthMax);
    }

    public void TakeDamage(int amount)
    {
        healthCurrent -= amount;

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
        flashRoutine = null;
    }
}
