using System.Collections;
using UnityEngine;

public class SeekingBullet : MonoBehaviour
{
    private Transform _target;
    private Rigidbody2D _rb;
    [SerializeField] private float bulletAcceleration = 0.1f;
    [SerializeField] private float seekingTime = 3f;
    private bool isSeeking = true;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        StartCoroutine(StopSeeking(seekingTime));
    }

    void FixedUpdate()
    {
        if (isSeeking)
        {
            Vector2 direction = _target.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
            _rb.linearVelocity += direction.normalized * (bulletAcceleration * Time.deltaTime);
        }
    }

    private IEnumerator StopSeeking(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        isSeeking = false;
    }

    // getter-setter methods
    public void SetTarget(Transform target)
    {
        _target = target;
    }
}
