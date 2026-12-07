using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public Rigidbody2D PlayerRB;
    public Rigidbody2D BulletPrefab;

    [Header("Ammo & Fire Rate")]
    [SerializeField] private float _fireRate = 3f;
    [SerializeField] private int _maxAmmo = 5;
    [SerializeField] private float _reloadTime = 1f;
    
    public float FireRate => _fireRate;
    public float ReloadTime => _reloadTime;
    public int MaxAmmo => _maxAmmo;


    private int _currentAmmo;
    private float _nextFireTime; // earliest time player can shoot again
    private float _reloadEndTime; // earliest moment reload is finished
    private bool _isReloading;
    
    public int CurrentAmmo => _currentAmmo;
    public bool IsReloading => _isReloading;
    
    // used to fill in reload bar; 0 when reload starts, 1 when it finishes
    public float ReloadProgress => _isReloading ? Mathf.Clamp01(1f - (_reloadEndTime - Time.time) / _reloadTime) : 0f;
    
    [Header("Bullet Information")]
    [SerializeField] private float _bulletSpread = 5f;
    [SerializeField] private float _bulletSpeed = 20f;
    [SerializeField] private int _bulletDamage = 10;
    
    public float BulletSpread => _bulletSpread;
    public float BulletSpeed => _bulletSpeed;
    public int BulletDamage => _bulletDamage;
    public float bulletLifetime;

    [Header("Other Information")] [SerializeField]
    private int _luck = 0; // every run starts with no luck

    public int Luck => _luck;

    private InputAction shootAction;

    void OnEnable()
    {
        shootAction = InputSystem.actions.FindAction("Attack");
        shootAction.Enable();
    }

    void Start()
    {
        _currentAmmo = _maxAmmo;
    }

    void Update()
    {
        // if reloading, count down reload timer and prevent shooting
        if (_isReloading)
        {
            if (Time.time >= _reloadEndTime)
                EndReload();
            return;
        }
        
        // allow manual reloads by pressing 'R'
        if (Keyboard.current.rKey.wasPressedThisFrame && _currentAmmo < _maxAmmo)
        {
            StartReload();
            return;
        }
        
        // can still click to fire, but can also hold mouse down; shots limited by fire rate
        if (shootAction.IsPressed() && Time.time >= _nextFireTime)
        {
            Shoot();
            _currentAmmo--;
            _nextFireTime = Time.time + 1f / _fireRate; // sets next time weapon can fire

            // automatically reload if player runs out of ammo
            if (_currentAmmo <= 0)
                StartReload();
        }
    }

    // get direction to fire bullet, spawn it in, and give it initial velocity; also destroy bullet after a certain time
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

    void StartReload()
    {
        _isReloading = true;
        _reloadEndTime = Time.time + _reloadTime;
    }

    void EndReload()
    {
        _isReloading = false;
        _currentAmmo = _maxAmmo;
    }
    
    // getter-setter methods
    // should all be self-explanatory; but note that some increase via percentage while others increase via just a constant
    public void ChangeBulletSpread(float changeValue)
    {
        _bulletSpread += changeValue;
        _bulletSpread = Mathf.Max(0, _bulletSpread);
    }
    
    public void ChangeBulletSpeed(float changeValue)
    {
        _bulletSpeed = Mathf.RoundToInt(_bulletSpeed * (1 + changeValue / 100f));
        _bulletSpeed = Mathf.Max(0, _bulletSpeed);
    }
    
    public void ChangeBulletDamage(int changeValue)
    {
        _bulletDamage = Mathf.RoundToInt(_bulletDamage * (1 + changeValue / 100f));
        _bulletDamage = Mathf.Max(0, _bulletDamage);
    }
    
    public void ChangeFireRate(int changeValue)
    {
        _fireRate += changeValue;
        _fireRate = Mathf.Max(0, _fireRate);
    }
    
    public void ChangeLuck(int changeValue)
    {
        _luck += changeValue;
        _luck = Mathf.Min(_luck, 10); // caps Luck at 10 to prevent excessive rare upgrade spawning
    }
    
    public void ChangeMaxAmmo(int changeValue)
    {
        _maxAmmo += changeValue;
        _maxAmmo = Mathf.Max(0, _maxAmmo);
        _currentAmmo = _maxAmmo; // automatically fills ammo to max
    }
    
    public void ChangeReloadSpeed(float changeValue)
    {
        _reloadTime -= changeValue;
        _reloadTime = Mathf.Max(0.1f, _reloadTime); // prevents reloads faster than 0.1 seconds
    }
}
