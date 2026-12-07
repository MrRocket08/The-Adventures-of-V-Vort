**VIEW THIS FILE IN CODE MODE**

Overview: How your project is structured. What are its main files or components, what is each responsible for, and how do they fit together? (A diagram is welcome but not required.)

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


      
Q: Key design decisions. At least three significant decisions you made. For each, explain what you chose, what alternatives you considered, why you chose as you did, and what tradeoffs you accepted. Decisions might involve your choice of language or framework, how you structured your data or database, how you organized your code, how you handled a tricky feature, or what you chose to leave out.
A: 1. The decision to make the game in Unity as opposed to Godot or Pygame. We wanted to construct the game in Unity because of the natural framework it has for 2D tilesets, 2D physics, and AI pathfinding integration; Salar also has familiarity with the game engine, so we would be engaging with a known tool (as opposed to Godot or Pygame, with which we have less experience)
2. The decision to make an abstract, easily-inheritable Consumable system. Originally, we planned to have each consumable contain a completely unique script with unique values (e.g. moveSpeedIncrease, bulletDamageIncrease) that would allow it to change player attributes in various ways. However, after brainstorming, Salar realized that it would be a more streamlined system if all consumables inherited from a master Consumable script and the master script contained just one value that each consumable can use its own way; that way, every inheriting script can simply take that central value and apply it in new ways. We also changed the master Consumable script to share an info-displaying script that the inheriting scripts reference. This way, adding a new Consumable was very simple: all we needed was a new sprite and a short, unique Consumable script. We overhauled the system and it worked great.
3. The decision to skip adding a boss. That was a big goal of ours starting out, but as we found out, there's so much that goes into not only programming functional enemies, but also making them enjoyable, appropriately difficulty, and valuable from a game design perspective. We really wanted to have a boss to cap off the game experience -- however, considering the time we had left, we realized that several other features (e.g. consumables, quality-of-life features) were much higher priority. We thus made the difficult decision to halt our plan of having a boss in the game.



Q: A challenge you overcame. Describe at least one bug or problem that took real effort to solve: what the symptom was, how you figured out its cause, and how you fixed it.
A: We had a pretty tough time working through the enemy pathfinding algorithm. Originally, we tried to implement a well known path finding algorithm online called A* but it ended up being very bulky, and proved to be more problematic than helpful. Ultimately, we opted to switch to Unity's built in pathfinding algorithm. However, the transition was difficult because Salar's computer had a disagreement with Git and iCloud where files would automatically make copies of themselves. This made it increasingly difficult to effectively delete the A* algorithm from our asset files in a clean way through GitHub. Ultimately, we were able to remedy the issue by moving the folder on Salar's computer to a place not shared with iCloud, which then made it easier to delete the A* file and free up more memory so our came would run and load quicker with the built-in Unity pathfinding.



Q: Looking back. What would you do differently if you started over, and what would you add with more time?
A: We would have loved to implement more quality of life features if we had more time. Things like player and enemy health bars, bullets disappearing inside walls, or all enemies spawning within the wave at once rather than spreading them out over two or three sub-wave spawns would all be nice to have. If we were to start over again and program this project from the ground up, we think it would be much simpler to tackle the general frameworks for consumables, enemies, and the Game Master first, and then build everything else within the gaps rather than starting small and building up from there. This way, every piece of code and implementation of components in the Unity editor would all be more consistent, readable, and expandable than they are now.



AI disclosure. How you used AI tools, if at all. Specifically:
    Q: Which tools you used, and for what (e.g., brainstorming, learning a new library, debugging, generating boilerplate, writing features, writing documentation).
    A: We used Claude for some programming, but relied very little on it. Generally, our issues were that we knew what we wanted to implement in the game and how generally we wanted it to work, but simply didn't know the keywords and syntax to get it to happen in C# and with the Unity libraries. Claude helped with turning half-pseudo-code (things that were implemented but might just have had a wrong keyword or syntax here and there) into something that the Unity editor can read and execute. This was only utilized in a few cases where we simply didn't know how exactly to implement our ideas, but instead of having Claude flat out write the program itself, we had it teach the concepts to us, and then we handwrote the code ourselves.

    Q: Two or three representative examples of your use of AI. For each, briefly summarize what you asked, what you got back, and what you did with it: did you use it as-is, modify it, or reject it, and why?
        1: Salar asked Claude about what it thought the best way to make a broad enemy architecture was, and it came up with the system utilizing EnemeyMotor, EnemyBrain, EnemyAttack. It was originally more components than these three, so he conversed with Claude more and tried to find a happy medium which was simpler and easier to implement. Ultimately, he got it down to these three tools and used Claude's advice to implement the features by hand.
        2: On the other hand, we also used AI to write a very small section of our program. This was a part that was a bit more niche of a use case, and it was at a point where we were already focusing on more important parts of the game towards the end of our design process. For the dynamically-looping music player and the death and start screens, we thought that it would be a better use of our time to give Claude a detailed specification for what we wanted these two (relatively simple, but just arduous to implement) systems look like. We then just let Claude program the functions for these and teach us how they worked so we could go in and manually verify that they did what we wanted them to do. They worked well on the first try, so there was no need to change much at all! We rarely used this strategy, though.

    Q: Which parts of your project, if any, are substantially AI-generated.
    A: The parts of the Game Master that handle the start and death screens and the dynamic music looper
