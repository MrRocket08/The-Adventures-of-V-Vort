using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public Rigidbody2D PlayerRB;
    public Rigidbody2D BulletPrefab;
    [SerializeField] private float _bulletSpread = 5f;
    [SerializeField] private float _bulletSpeed = 20f;
    [SerializeField] private int _bulletDamage = 10;
    public float bulletLifetime;

    private InputAction shootAction;

    // OnEnable is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        shootAction = InputSystem.actions.FindAction("Attack");
        shootAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (shootAction.WasPressedThisFrame())
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // get the mouse screen position and then convert it to world position (compatible with PlayerRB)
        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(mouseScreen);

        // Direction from player to mouse, normalized to magnitude of 1
        Vector2 shootDirection = (mouseWorld - PlayerRB.position).normalized;

        // Spawn the bullet at the player and point it in the right direction
        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        angle += Random.Range(-_bulletSpread, _bulletSpread);
        Rigidbody2D bullet = Instantiate(BulletPrefab, PlayerRB.position, Quaternion.Euler(0, 0, angle));
        
        bullet.linearVelocity = bullet.transform.right * _bulletSpeed;
        bullet.gameObject.GetComponent<Damage>().damageAmount = _bulletDamage;

        // kill the bullet after specified time so they don't pile up
        Destroy(bullet.gameObject, bulletLifetime);
    }
    
    // getter-setter methods
    public void ChangeBulletSpread(float changeValue)
    {
        _bulletSpread += changeValue;
        _bulletSpread = Mathf.Max(0, _bulletSpread);
    }
    
    public void ChangeBulletSpeed(float changeValue)
    {
        _bulletSpeed += Mathf.RoundToInt(_bulletSpeed * (1 + changeValue / 100f));
        _bulletSpeed = Mathf.Max(0, _bulletSpread);
    }
    
    public void ChangeBulletDamage(int changeValue)
    {
        _bulletDamage += Mathf.RoundToInt(_bulletDamage * (1 + changeValue / 100f));
        _bulletDamage = Mathf.Max(0, _bulletDamage);
    }
}
