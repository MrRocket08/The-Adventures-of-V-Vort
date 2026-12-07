using System.Collections;
using UnityEngine;

public class SeekingBullet : MonoBehaviour
{
    private Transform _target;
    private Rigidbody2D _rb;
    private float _speed;
    [SerializeField] private float _turnSpeed;
    [SerializeField] private float seekingTime = 3f;
    private bool isSeeking = true;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        StartCoroutine(StopSeeking(seekingTime));
    }

    void Start()
    {
        _speed = _rb.linearVelocity.magnitude;
    }

    // The following function was written under the guidance of Claude Code
    void FixedUpdate()
    {
        if (!isSeeking || _target == null) return;
        
        // current velocity angle
        float currentAngle = Mathf.Atan2(_rb.linearVelocity.y, _rb.linearVelocity.x) * Mathf.Rad2Deg;
        
        // intended velocity angle
        Vector2 targetDirection = (_target.position - transform.position).normalized;
        float targetAngle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
        
        // turns towards intended angle by a bit every frame
        float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, _turnSpeed * Time.fixedDeltaTime);
        
        // now change direction of velocity to new direction
        float rad = newAngle * Mathf.Deg2Rad;
        _rb.linearVelocity = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * _speed;
        _rb.MoveRotation(newAngle);
    }

    // triggers seeking bullets to lose "lock" after specified time
    private IEnumerator StopSeeking(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        isSeeking = false;
        yield return new WaitForSeconds(seconds);
        Destroy(gameObject);
    }

    // getter-setter methods
    public void SetTarget(Transform target)
    {
        _target = target;
    }
}
