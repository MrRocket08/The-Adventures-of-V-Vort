using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using System;

public class GameMaster : MonoBehaviour
{
    public int difficulty = 1;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private GameObject[] consumablePrefabs;
    [SerializeField] private int maxEnemies = 20;
    [SerializeField] private float waveScaling = 1.25f; //exponent to scale points per wave
    [SerializeField] private int upgradesPerWave = 3;
    [Header("Enemy Spawning")]
    [SerializeField] private Tilemap floorTilemap;
    [SerializeField] private Tilemap wallTilemap;
    [SerializeField] private float minSpawnDistance = 6f;
    [SerializeField] private Vector2 upgradeSpawnPosition = Vector2.zero;
    [SerializeField] private float upgradeSpacing = 2f;
    [Header("Upgrade Rarity")]
    [SerializeField] private float[] rarityWeights = { 0f, 6f, 3f, 1f }; // index = rarity; [0] unused
    [SerializeField] private float luckBonusPerTier = 0.25f; // extra weight per luck point, per tier above common

    private readonly List<GameObject> enemies = new List<GameObject>();
    private readonly List<GameObject> upgrades = new List<GameObject>();
    private float spawnThreshold = 0.7f;
    private int waveNumber = 1;

    [Header("Menus")]
    [SerializeField] private string gameTitle = "The Adventures of V-Vort";
    [SerializeField] private Color startScreenColor = new Color(0.08f, 0.08f, 0.12f, 1f);
    [SerializeField] private Color deathScreenColor = new Color(0.25f, 0.02f, 0.02f, 0.85f);
    [SerializeField] private Color buttonColor = new Color(0.2f, 0.2f, 0.28f, 1f);

    private enum State { Menu, SpawningWave, Fighting, ChoosingUpgrade, Dead }
    private State state = State.Menu;

    // Survives the scene reload so "Retry" can skip straight past the start screen
    private static bool skipStartScreen;
    private bool restarting;

    private GameObject player;
    private HealthManager hm;
    private PlayerAttack pa;
    private MusicPlayer music;
    private GameObject startScreen, deathScreen;
    private Text deathSubtitle;

    void Awake()
    {
        OnGameWake();
    }

    // ---------- Game flow ----------

    // Runs when the game (scene) wakes: builds the menus and shows the start screen,
    // unless we got here from the death screen's Retry button.
    void OnGameWake()
    {
        BuildMenus();

        music = FindAnyObjectByType<MusicPlayer>();
        if (music == null)
            Debug.LogWarning("GameMaster: no MusicPlayer in the scene; menus and game will be silent.");

        player = GameObject.FindGameObjectWithTag("Player");
        hm = player.GetComponent<HealthManager>();
        pa = player.GetComponent<PlayerAttack>();
        if (player != null && player.TryGetComponent(out HealthManager playerHealth))
            playerHealth.Died += OnPlayerDeath;
        else
            Debug.LogWarning("GameMaster: no Player with a HealthManager found; death screen won't trigger.");

        if (skipStartScreen)
        {
            skipStartScreen = false;
            StartRound(true);
        }
        else
        {
            ShowStartScreen();
        }
    }

    // Runs when the player's health hits zero.
    void OnPlayerDeath()
    {
        state = State.Dead;
        deathSubtitle.text = $"You made it to wave {waveNumber}";
        deathScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    void ShowStartScreen()
    {
        state = State.Menu;
        startScreen.SetActive(true);
        deathScreen.SetActive(false);
        SetPlayerControl(false);
        Time.timeScale = 0f;
        if (music != null) music.PlayMenuMusic();
    }

    // isRetry: came from the death screen's Retry, so lead in with the plain bass
    // instead of handing off from the menu's bass loop
    void StartRound(bool isRetry)
    {
        startScreen.SetActive(false);
        deathScreen.SetActive(false);
        SetPlayerControl(true);
        Time.timeScale = 1f;
        state = State.SpawningWave;
        if (music != null)
        {
            if (isRetry) music.PlayRetryMusic();
            else music.PlayGameMusic();
        }
    }

    // Reloading the scene resets the player, enemies, upgrades and wave count in one go
    void RestartGame(bool goStraightToRound)
    {
        if (restarting) return;  // ignore extra clicks while the music fades
        restarting = true;
        skipStartScreen = goStraightToRound;
        StartCoroutine(ReloadScene(fadeMusic: goStraightToRound));
    }

    IEnumerator ReloadScene(bool fadeMusic)
    {
        if (fadeMusic && music != null)
            yield return music.FadeOut();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Stops the player from moving or shooting (e.g. clicking a menu button) while a menu is open
    void SetPlayerControl(bool enabled)
    {
        if (player == null) return;
        if (player.TryGetComponent(out PlayerMovement movement)) movement.enabled = enabled;
        if (player.TryGetComponent(out PlayerAttack attack)) attack.enabled = enabled;
    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case State.Menu:
            case State.Dead:
                break;

            case State.SpawningWave:
                SpawnWave();
                state = State.Fighting;
                break;

            case State.Fighting:
                if (AllDestroyed(enemies))
                {
                    // heals player to full (really wonky implementation bc of current architecture)
                    hm.ChangeMaxHealth(0);
                    
                    // sets player ammo to full; again, wonky implementation
                    player.GetComponent<PlayerAttack>().ChangeMaxAmmo(0);
                    
                    SpawnUpgrades();
                    state = State.ChoosingUpgrade;
                }
                break;

            case State.ChoosingUpgrade:
                if (UpgradePickedUp())
                {
                    ClearRemainingUpgrades();
                    waveNumber++;
                    state = State.SpawningWave;
                }
                break;
        }
    }

    void SpawnWave()
    {
        enemies.Clear();
        int maxPoints, points;
        maxPoints = points = (int) Math.Pow(waveNumber, waveScaling) * difficulty;
        float maxSingleCost = Mathf.Max(spawnThreshold * maxPoints, 1);

        // Each enemy takes one tile off this list, so no two share a tile
        List<Vector3> spawnPoints = GetSpawnPoints();
        List<GameObject> affordable = new List<GameObject>();

        while (points > 0 && enemies.Count < maxEnemies && spawnPoints.Count > 0)
        {
            // which enemies can we still buy with the points left?
            affordable.Clear();
            foreach (GameObject prefab in enemyPrefabs)
            {
                int cost = (int) prefab.GetComponent<EnemyBrain>().Data.rating;
                if (cost <= points && cost <= maxSingleCost)
                    affordable.Add(prefab);
            }
            if (affordable.Count == 0) break; // nothing fits the leftover points

            GameObject enemy = affordable[UnityEngine.Random.Range(0, affordable.Count)];
            int rating = (int) enemy.GetComponent<EnemyBrain>().Data.rating;

            int index = UnityEngine.Random.Range(0, spawnPoints.Count);
            Vector3 spawnPos = spawnPoints[index];
            spawnPoints.RemoveAt(index);

            enemies.Add(Instantiate(enemy, spawnPos, Quaternion.identity));
            points -= rating;
        }

        if (enemies.Count == 0)
            Debug.LogWarning($"GameMaster: wave {waveNumber} spawned nothing (points: {maxPoints}, open tiles: {spawnPoints.Count}).");
    }

    // Returns the world-space centers of every open tile (floor, no wall)
    // that is at least minSpawnDistance away from the player.
    List<Vector3> GetSpawnPoints()
    {
        List<Vector3> points = new List<Vector3>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Vector2 playerPos = player != null ? (Vector2) player.transform.position : Vector2.zero;

        floorTilemap.CompressBounds();
        foreach (Vector3Int cell in floorTilemap.cellBounds.allPositionsWithin)
        {
            if (!floorTilemap.HasTile(cell)) continue;

            Vector3 world = floorTilemap.GetCellCenterWorld(cell);
            if (wallTilemap != null && wallTilemap.HasTile(wallTilemap.WorldToCell(world))) continue;
            if (Vector2.Distance(world, playerPos) < minSpawnDistance) continue;

            points.Add(world);
        }
        return points;
    }

    // places upgrades at equally-spaced points and adds them to the upgrades list
    void SpawnUpgrades()
    {
        upgrades.Clear();
        float startX = -(upgradesPerWave - 1) * upgradeSpacing / 2f;
        for (int i = 0; i < upgradesPerWave; i++)
        {
            GameObject prefab = PickWeightedUpgrade();
            Vector2 pos = upgradeSpawnPosition + new Vector2(startX + i * upgradeSpacing, 0);
            upgrades.Add(Instantiate(prefab, pos, Quaternion.identity));
        }
    }

    // The following function was generated with the use of Claude Code
    // converts a consumable's rarity (1 = common, 2 = uncommon, 3 = rare) into a weight from rarityWeights
    float GetWeight(GameObject prefab)
    {
        int rarity = prefab.GetComponent<Consumable>().rarity;
        rarity = Mathf.Clamp(rarity, 1, rarityWeights.Length - 1);
        float baseWeight = rarityWeights[rarity];

        // luck adds weight to rarer tiers: common unchanged, uncommon +1x bonus, rare +2x bonus per luck point
        int luck = pa != null ? pa.Luck : 0;
        float luckMultiplier = 1f + luck * luckBonusPerTier * (rarity - 1);

        return baseWeight * luckMultiplier;
    }

    // The following function was generated with the use of Claude Code
    // weighted random pick: each upgrade's chance is its weight divided by the total weight
    GameObject PickWeightedUpgrade()
    {
        // 1. total number of "tickets"
        float total = 0f;
        foreach (GameObject prefab in consumablePrefabs)
            total += GetWeight(prefab);

        // 2. draw a ticket
        float roll = UnityEngine.Random.Range(0f, total);

        // 3. find which upgrade holds it
        foreach (GameObject prefab in consumablePrefabs)
        {
            roll -= GetWeight(prefab);
            if (roll < 0f) return prefab;
        }

        // only reached through float rounding at the very end
        return consumablePrefabs[consumablePrefabs.Length - 1];
    }

    // checks if a single upgrade has been picked up (signal to start next round)
    // checks if a single upgrade has been picked up (signal to start next round)
    bool UpgradePickedUp()
    {
        foreach (GameObject upgrade in upgrades)
            if (upgrade == null) return true;
        return false;
    }

    void ClearRemainingUpgrades()
    {
        foreach (GameObject upgrade in upgrades)
            if (upgrade != null) Destroy(upgrade);
        upgrades.Clear();
    }

    // checks if all enemies in the wave have been killed
    bool AllDestroyed(List<GameObject> list)
    {
        foreach (GameObject entity in list)
            if (entity != null) return false;
        return true;
    }

    // ---------- Menu UI (built in code so the scene doesn't need a Canvas set up) ----------

    // The following function was generated with the use of Claude Code
    void BuildMenus()
    {
        // Buttons need an EventSystem to receive clicks; use the new Input System's module
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem));
            es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        GameObject canvasObj = new GameObject("Menu Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Start screen: title, Start, Quit
        startScreen = CreatePanel(canvasObj.transform, "Start Screen", startScreenColor);
        CreateText(startScreen.transform, gameTitle, 96, FontStyle.Bold);
        CreateSpacer(startScreen.transform, 40);
        CreateButton(startScreen.transform, "Start", () => StartRound(false));
        CreateButton(startScreen.transform, "Quit", QuitGame);

        // Death screen: message, Retry, Main Menu, Quit
        deathScreen = CreatePanel(canvasObj.transform, "Death Screen", deathScreenColor);
        CreateText(deathScreen.transform, "You Died", 110, FontStyle.Bold);
        deathSubtitle = CreateText(deathScreen.transform, "", 44, FontStyle.Normal);
        CreateSpacer(deathScreen.transform, 40);
        CreateButton(deathScreen.transform, "Retry", () => RestartGame(true));
        CreateButton(deathScreen.transform, "Main Menu", () => RestartGame(false));
        CreateButton(deathScreen.transform, "Quit", QuitGame);

        startScreen.SetActive(false);
        deathScreen.SetActive(false);
    }

    // The following function was generated with the use of Claude Code
    // Full-screen colored panel that stacks its children vertically in the center
    GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        panel.GetComponent<Image>().color = color;

        VerticalLayoutGroup layout = panel.GetComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 20;
        layout.childControlWidth = layout.childControlHeight = false;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;
        return panel;
    }

    // The following function was generated with the use of Claude Code
    Text CreateText(Transform parent, string content, int fontSize, FontStyle style)
    {
        GameObject obj = new GameObject("Text", typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<RectTransform>().sizeDelta = new Vector2(1600, fontSize * 1.4f);

        Text text = obj.GetComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        return text;
    }

    // The following function was generated with the use of Claude Code
    void CreateSpacer(Transform parent, float height)
    {
        GameObject obj = new GameObject("Spacer", typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<RectTransform>().sizeDelta = new Vector2(10, height);
    }

    // The following function was generated with the use of Claude Code
    void CreateButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick)
    {
        GameObject obj = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<RectTransform>().sizeDelta = new Vector2(400, 90);
        obj.GetComponent<Image>().color = Color.white;

        Button button = obj.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = buttonColor;
        colors.highlightedColor = buttonColor * 1.5f;
        colors.pressedColor = buttonColor * 0.7f;
        colors.selectedColor = buttonColor;
        button.colors = colors;
        button.onClick.AddListener(onClick);

        Text text = CreateText(obj.transform, label, 44, FontStyle.Bold);
        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
    }
}
