Overview. How your project is structured. What are its main files or components, what is each responsible for, and how do they fit together? (A diagram is welcome but not required.)

/Assets
  /Music
    Contains music layers made by DylAdams for dynamic music playing in the game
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
    Contains all the aseprite sprites, including tilesets, that MrRocket08 made for the game
  /TextMesh Pro
    TextMeshPro assets used for displaying information in the game
  /Tilesets
    Contains all the actual Unity tileset objects used to build the world
  /Welcome
    misc.
/Packages
  misc.
      
Key design decisions. At least three significant decisions you made. For each, explain what you chose, what alternatives you considered, why you chose as you did, and what tradeoffs you accepted. Decisions might involve your choice of language or framework, how you structured your data or database, how you organized your code, how you handled a tricky feature, or what you chose to leave out.
A challenge you overcame. Describe at least one bug or problem that took real effort to solve: what the symptom was, how you figured out its cause, and how you fixed it.
Looking back. What would you do differently if you started over, and what would you add with more time?
AI disclosure. How you used AI tools, if at all. Specifically:
Which tools you used, and for what (e.g., brainstorming, learning a new library, debugging, generating boilerplate, writing features, writing documentation).
Two or three representative examples of your use of AI. For each, briefly summarize what you asked, what you got back, and what you did with it: did you use it as-is, modify it, or reject it, and why?
Which parts of your project, if any, are substantially AI-generated.
If you didn’t use AI at all, you should indicate so as well.
