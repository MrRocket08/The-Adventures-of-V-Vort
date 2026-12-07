**VIEW THIS FILE IN CODE MODE**

Overview. How your project is structured. What are its main files or components, what is each responsible for, and how do they fit together? (A diagram is welcome but not required.)

/Assets
  /Music
    Contains music layers made by Dylan for dynamic music playing in the game
  /Physics Materials
    Contains NoSlipWalls, a physics material used to make walls frictionless
  /Prefabs
    /Consumables
      Here are all of the actual upgrade objects that get spawned in by GameMaster at the end of each round
    /Enemies
      Here are the three enemy objects that get spawned in by GameMaster at the start of each round
      AlgebraWarrior.prefab
      DelFirer.prefab
      IntegralSeeker.prefab
    Bullet.prefab
    EnemyRingShot.prefab
    EnemySeekShot.prefab
    EnemyShot.prefab
  /Scenes
    /SampleScene
      Contains the navmesh used for enemy pathfinding
    SampleScene.unity -> the actual space in which the game takes place
  /Scripts (the big one!)
    /Attributes
      CameraFollow.cs
      Damage.cs
      HealthManager.cs
    /Consumables
      Here are the ten derived consumable scripts and their parent, Consumable.cs
    /Enemies
      /Enemy Data
        Here are the ScriptableObjects that contain raw data (e.g. health, moveSpeed) for enemies
      EnemyAttack.cs
      EnemyBrain.cs
      EnemyMotor.cs
      RingAttack.cs
      SeekAttack.cs
      SingleShotAttack.cs
    /UI
      AmmoUI.cs
    Bullet.cs
    GameMaster.cs
    MusicPlayer.cs
    PlayerAttack.cs
    PlayerMovement.cs
    SeekingBullet.cs
  /Settings
  /Sprites
    Contains all the aseprite sprites, including tilesets, that Salar made for the game
  /TextMesh Pro
    TextMeshPro assets used for displaying information in the game
  /Tilesets
    Contains all the actual Unity tileset objects used to build the world
  /Welcome
    misc.
/Packages
  misc.

The game loop is run by a GameMaster, which -- through the GameMaster script -- spawns waves of Enemy prefabs based on a difficulty function. A certain number of points is available per wave, and every enemy has a score; GameMaster spends points to put enemies in the world, and enemies with more points thus appear in smaller numbers. At the end of each wave, GameMaster spawns three Consumable upgrades based on a rarity ticket system; rarer tiers of upgrades appear at proportionally smaller rates. The Luck attribute is also managed in GameMaster; Luck increases the spawn chance of upgrades in proportion to Luck *and* their rarity. Luck also comes with a getter-setter method, allowing Consumable upgrades to change this attribute when the player picks them up. When the Player selects a Consumable upgrade, the difficulty function scales up to gain more points, and the next wave begins. GameMaster also handles switching to a Start/End screen when the player opens the game or dies, respectively.

All consumable upgrades inherit from the abstract base Consumable class, which creates the upgrade value of the Consumable (e.g. +25% bullet damage) from a random range, provides functionality for a consumable to display its relevant upgrade info through the DisplayText() function, and allows a Consumable to be picked up by the player via OnTriggerEnter2D(), which calls PickUp(). Thanks to this abstract base class, new Consumables need only have a short child script that overrides DisplayText() with Consumable-specific info and, in PickUp(), actually boosts the attribute of the player that the Consumable is meant to change.

The Player is managed by two scripts: PlayerMovement and PlayerAttack. PlayerMovement takes in input and moves the player around the world accordingly. PlayerAttack fires bullets through the Shoot() function, which fires a Bullet prefab in the direction of the cursor. Keeping track of whether the player is allowed to shoot (e.g. whether they're reloading or not) is done through the Update() function. Various attributes of the player's weapon, such as fireRate, maxAmmo, reloadTime, bulletDamage, etc. are also managed in this script by a variety of getter-setter methods, allowing Consumable upgrades to change player attributes when the player picks them up.

The ammo information and reload bar that appear under the Player are handled by the AmmoUI script, which updates ammo count and fills the reload bar in the Update() function.

Each enemy is split into four component scripts to generalize functions and make it easier to add new enemies. EnemyData has the raw info (point cost, health, detection range, etc.) that enemy scripts draw on. EnemyMotor handles moving the enemy using Unity's NavMesh system, and EnemyBrain is a state machine that switches the enemy between Idle, Chase, Attack, Retreat, and Dead within the Update() function. Resulting behaviors are handled by the UpdateIdle(), UpdateChase(), etc. functions. Every enemy also has an attack script that inherits from EnemyAttack, an abstract base class that allows for easy construction of new attacks. If conditions are valid, EnemyAttack calls TryAttack() from the UpdateAttack() function, which proceeds to call the attack script. To add a new enemy was simple: only new attack script and EnemyData were needed, and the rest was handled via the general functions in EnemyBrain and EnemyMotor.

How does damage and health work? We built a shared architecture for all damageable objects -- player, enemies, and bullets included -- that utilizes the Damage and HealthManager scripts. In Damage, the OnTriggerEnter2D() function checks if the current object has struck another; if it has, and the other object is damageable, the script accesses the other object's HealthManager script and calls TakeDamage(). TakeDamage() is a function in HealthManager that reduces health (if the object getting damaged is not invincible) and calls HitFlash(), a function that flashes the damaged object for visual effect. Two player attributes, healthMax and invincibilityDuration, are also managed in this script by their respective getter-setter methods, allowing Consumable upgrades to change player attributes when the player picks them up.

Two miscellaneous scripts are CameraFollow and MusicPlayer. CameraFollow is attached to the scene's main camera and, every frame, calls LateUpdate() to interpolate the main camera towards a position that lies between the Player and the mouse cursor (so the player can sort of "look" around with the mouse). MusicPlayer is attached to the Soundtrack object and does two things: first, it loops a music bass line on the Start menu and crossfades into the full soundtrack once the player presses "Play" on the main menu; second, when the player dies, MusicPlayer continues the music until the player hits "Restart", at which point the music fades out and restarts.
