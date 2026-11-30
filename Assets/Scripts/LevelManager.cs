using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>, IDataPersistence
{
    [Serializable]
    public class LevelData
    {
        public string name = "Level";
        [Tooltip("Status text header. Empty = '[LEVEL 1]' for the first level, '[LEVEL n UNLOCKED]' for later ones.")]
        public string statusHeader = "";
        public GameObject[] enemies;
        public GameObject[] villagers;
        [Tooltip("Collider that blocks the way INTO this level. Enabled until the previous level is cleared. (Ignored for the first level.)")]
        public Collider entryBlocker;
    }

    [Serializable]
    public class Warehouse
    {
        public int id = 1;
        public Animator animator;
        public Collider doorCollider;
        public string openAnimation = "WareHOUSEOPENNN";
        public string closeAnimation = "WareHOUSECLOSEEE";
        [HideInInspector] public bool isOpen;
    }

    [Header("Levels (in play order)")]
    [SerializeField] private List<LevelData> levels = new List<LevelData>();

    [Header("Warehouses")]
    [SerializeField] private List<Warehouse> warehouses = new List<Warehouse>();
    [SerializeField] private string requiredItemName = "Key";
    [SerializeField] private float interactDistance = 15f;

    [Header("Player references")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private WeaponSwap playerWeaponSwap;

    [Header("Debug (read only)")]
    [SerializeField] private bool debugDataLoaded;
    [SerializeField] private int debugCurrentLevel;   

    private bool[] cleared;
    private bool hasLoadedData;
    private string lastStatusText;
    private float loadWaitTimer;
    private const float MaxLoadWait = 2f;

    protected override void Awake()
    {
        base.Awake();   
        cleared = new bool[levels.Count];
    }

    private void OnDisable()
    {
        if (DataPersistenceManager.Instance != null)
            DataPersistenceManager.Instance.UnregisterDataPersistence(this);
    }

    private void Start()
    {
        if (DataPersistenceManager.Instance != null)
            DataPersistenceManager.Instance.RegisterDataPersistence(this);
        else
            Debug.LogWarning("Data Persistance Manger not found");
        UpdateEntryBlockers();
    }

  
    public bool IsLevelCleared(int levelNumber)
    {
        int i = levelNumber - 1;
        return cleared != null && i >= 0 && i < cleared.Length && cleared[i];
    }

   
    public void LoadData(GameData data)
    {
        if (cleared.Length > 0) cleared[0] = data.isLevel1Cleared;
        if (cleared.Length > 1) cleared[1] = data.isLevel2Cleared;

        for (int i = 0; i < levels.Count; i++)
            if (cleared[i]) DeactivateAll(levels[i]);

        UpdateEntryBlockers();
        hasLoadedData = true;
        debugDataLoaded = true;
    }

    public void SaveData(ref GameData data)
    {
        data.isLevel1Cleared = cleared.Length > 0 && cleared[0];
        data.isLevel2Cleared = cleared.Length > 1 && cleared[1];

        int remaining = 0;
        foreach (LevelData level in levels)
            remaining += level.enemies != null ? level.enemies.Length - CountInactiveOrDestroyed(level.enemies) : 0;

        data.remainingEnemiesCount = remaining;
    }

    private void DeactivateAll(LevelData level)
    {
        if (level.enemies != null) foreach (var e in level.enemies) if (e != null) e.SetActive(false);
        if (level.villagers != null) foreach (var v in level.villagers) if (v != null) v.SetActive(false);
    }

    private void Update()
    {
        CheckWarehouseInteractions();

        if (!hasLoadedData)
        {
            loadWaitTimer += Time.deltaTime;
            if (loadWaitTimer < MaxLoadWait) return;

            Debug.LogWarning("all levels uncleared.");
            hasLoadedData = true;
            debugDataLoaded = true;
        }

        int current = CurrentLevelIndex();
        debugCurrentLevel = current >= 0 ? current + 1 : 0;
        if (current >= 0) CheckLevelProgress(current);

        UpdateEntryBlockers();
    }

    private int CurrentLevelIndex()
    {
        for (int i = 0; i < cleared.Length; i++)
            if (!cleared[i]) return i;
        return -1;   
    }

    private void CheckLevelProgress(int index)
    {
        LevelData level = levels[index];

        int killed = CountInactiveOrDestroyed(level.enemies);
        int saved = CountInactiveOrDestroyed(level.villagers);

        if (IsLevelDone(level, killed, saved))
        {
            cleared[index] = true;
            UpdateEntryBlockers();

            bool isLast = index == levels.Count - 1;
            if (isLast)
            {
                PushStatus("<b>VICTORY!</b>\nAll Levels Cleared!");
                GameEvents.Victory();
                return;
            }

            GameEvents.LevelCleared(index + 1);  
        }

        PushStatus(BuildStatus(index, killed, saved));
    }

    private bool IsLevelDone(LevelData level, int killed, int saved)
    {
        bool enemiesExist = level.enemies != null && level.enemies.Length > 0;
        bool villagersExist = level.villagers != null && level.villagers.Length > 0;

        bool enemiesCleared = !enemiesExist || killed >= level.enemies.Length;
        bool villagersCleared = !villagersExist || saved >= level.villagers.Length;

        return enemiesCleared && villagersCleared && (enemiesExist || villagersExist);
    }

    private string BuildStatus(int index, int killed, int saved)
    {
        LevelData level = levels[index];

        string header = !string.IsNullOrEmpty(level.statusHeader)
            ? level.statusHeader
            : (index == 0 ? "<b>[LEVEL 1]</b>" : $"<b>[LEVEL {index + 1} UNLOCKED]</b>");

        string t = header;
        if (level.enemies != null && level.enemies.Length > 0) t += $"\nEnemies Killed: {killed}/{level.enemies.Length}";
        if (level.villagers != null && level.villagers.Length > 0) t += $"\nVillagers Saved: {saved}/{level.villagers.Length}";
        return t;
    }

    private void PushStatus(string text)
    {
        if (text == lastStatusText) return;
        lastStatusText = text;
        GameEvents.StatusTextChanged(text);
    }

    private int CountInactiveOrDestroyed(GameObject[] array)
    {
        if (array == null) return 0;
        int count = 0;
        foreach (GameObject obj in array)
            if (obj == null || !obj.activeSelf) count++;
        return count;
    }

    private void UpdateEntryBlockers()
    {
        for (int i = 1; i < levels.Count; i++)
        {
            Collider blocker = levels[i].entryBlocker;
            if (blocker != null) blocker.enabled = !cleared[i - 1];
        }
    }

    private void CheckWarehouseInteractions()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;
        if (playerTransform == null || playerWeaponSwap == null) return;

        foreach (Warehouse w in warehouses)
        {
            if (w.animator == null) continue;
            if (Vector3.Distance(playerTransform.position, w.animator.transform.position) > interactDistance) continue;

            if (IsPlayerHoldingRequiredItem()) ToggleWarehouse(w);
            else GameEvents.HintMessage($"You need to equip the {requiredItemName} to open the Level {w.id} Warehouse!");
        }
    }

    private bool IsPlayerHoldingRequiredItem()
    {
        foreach (GameObject item in playerWeaponSwap.equippedWeapons)
            if (item != null && item.activeInHierarchy && item.name.Contains(requiredItemName)) return true;
        return false;
    }

    private void ToggleWarehouse(Warehouse w)
    {
        w.isOpen = !w.isOpen;

        w.animator.Play(w.isOpen ? w.openAnimation : w.closeAnimation);
        if (w.doorCollider != null) w.doorCollider.enabled = !w.isOpen;

        GameEvents.DoorToggled(w.id, w.isOpen);
    }
}