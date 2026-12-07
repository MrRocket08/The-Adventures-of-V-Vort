Overview: How your project is structured. What are its main files or components, what is each responsible for, and how do they fit together? (A diagram is welcome but not required.)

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
      
Q: Key design decisions. At least three significant decisions you made. For each, explain what you chose, what alternatives you considered, why you chose as you did, and what tradeoffs you accepted. Decisions might involve your choice of language or framework, how you structured your data or database, how you organized your code, how you handled a tricky feature, or what you chose to leave out.
A: 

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