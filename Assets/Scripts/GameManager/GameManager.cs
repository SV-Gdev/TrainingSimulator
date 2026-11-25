using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Game logic only. All UI goes out through GameEvents; button presses come in through GameEvents.</summary>
public class GameManager : MonoBehaviour, IDataPersistence
{
    public static GameManager Instance { get; private set; }

    [Header("Level Progress Flags")]
    public bool isLevel1Cleared = false;
    public bool isLevel2Cleared = false;

    [Header("Level 1 Object Arrays")]
    public GameObject[] level1Villagers;
    public GameObject[] level1Enemies;

    [Header("Level 2 Object Arrays")]
    public GameObject[] level2Villagers;
    public GameObject[] level2Enemies;

    [Header("Level 2 Blocking Collider")]
    public Collider level2Collider;

    [Header("Scene")]
    [SerializeField] private string mainSceneName = "Main Menu Scene";

    [Header("Warehouse Interactions")]
    public Transform playerTransform;
    public WeaponSwap playerWeaponSwap;
    public Animator level1WarehouseAnim;
    public Animator level2WarehouseAnim;
    public Collider level1WarehouseDoorCollider;
    public Collider level2WarehouseDoorCollider;
    public float interactDistance = 15f;

    private bool isLevel1WarehouseOpen = false;
    private bool isLevel2WarehouseOpen = false;
    private bool hasLoadedData = false;
    private string lastStatusText = null;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        if (DataPersistenceManager.Instance != null)
            DataPersistenceManager.Instance.RegisterDataPersistence(this);

        GameEvents.OnSaveRequested += HandleSaveRequested;
        GameEvents.OnDontSaveRequested += HandleDontSaveRequested;
        GameEvents.OnReturnToMenuRequested += HandleReturnToMenu;
    }

    private void OnDisable()
    {
        if (DataPersistenceManager.Instance != null)
            DataPersistenceManager.Instance.UnregisterDataPersistence(this);

        GameEvents.OnSaveRequested -= HandleSaveRequested;
        GameEvents.OnDontSaveRequested -= HandleDontSaveRequested;
        GameEvents.OnReturnToMenuRequested -= HandleReturnToMenu;
    }

    private void Start()
    {
        UpdateLevelState();
    }

    // ------------------------- Save / Load -------------------------
    public void LoadData(GameData data)
    {
        isLevel1Cleared = data.isLevel1Cleared;
        isLevel2Cleared = data.isLevel2Cleared;

        if (isLevel1Cleared) DeactivateAll(level1Enemies, level1Villagers);
        if (isLevel2Cleared) DeactivateAll(level2Enemies, level2Villagers);

        UpdateLevelState();
        hasLoadedData = true;
    }

    public void SaveData(ref GameData data)
    {
        data.isLevel1Cleared = isLevel1Cleared;
        data.isLevel2Cleared = isLevel2Cleared;

        int l1Killed = CountInactiveOrDestroyedObjects(level1Enemies);
        int l1Total = level1Enemies != null ? level1Enemies.Length : 0;
        int l2Killed = CountInactiveOrDestroyedObjects(level2Enemies);
        int l2Total = level2Enemies != null ? level2Enemies.Length : 0;

        data.remainingEnemiesCount = (l1Total - l1Killed) + (l2Total - l2Killed);
    }

    private void DeactivateAll(GameObject[] enemies, GameObject[] villagers)
    {
        if (enemies != null) foreach (var e in enemies) if (e != null) e.SetActive(false);
        if (villagers != null) foreach (var v in villagers) if (v != null) v.SetActive(false);
    }

    // ------------------------- UI request handlers -------------------------
    private void HandleSaveRequested()
    {
        if (DataPersistenceManager.Instance != null)
        {
            DataPersistenceManager.Instance.SaveGame();
            GameEvents.GameSaved();
        }
        ResumeGame();
    }

    private void HandleDontSaveRequested() => ResumeGame();

    private void HandleReturnToMenu()
    {
        ResumeGame();
        SceneManager.LoadScene(mainSceneName);
    }

    private void PauseForPanel()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // ------------------------- Update -------------------------
    private void Update()
    {
        CheckWarehouseInteractions();

        if (!hasLoadedData) return;

        if (!isLevel1Cleared) CheckLevel1Progress();
        else if (!isLevel2Cleared) CheckLevel2Progress();

        UpdateLevelState();
    }

    // ------------------------- Warehouses -------------------------
    private void CheckWarehouseInteractions()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;
        if (playerTransform == null || playerWeaponSwap == null) return;

        TryInteract(1, level1WarehouseAnim);
        TryInteract(2, level2WarehouseAnim);
    }

    private void TryInteract(int id, Animator anim)
    {
        if (anim == null) return;
        if (Vector3.Distance(playerTransform.position, anim.transform.position) > interactDistance) return;

        if (IsPlayerHoldingKey()) ToggleWarehouse(id);
        else GameEvents.HintMessage($"You need to equip the Key to open the Level {id} Warehouse!");
    }

    private bool IsPlayerHoldingKey()
    {
        foreach (GameObject item in playerWeaponSwap.equippedWeapons)
            if (item != null && item.activeInHierarchy && item.name.Contains("Key")) return true;
        return false;
    }

    private void ToggleWarehouse(int id)
    {
        bool open;
        Animator anim;
        Collider doorCol;

        if (id == 1)
        {
            isLevel1WarehouseOpen = !isLevel1WarehouseOpen;
            open = isLevel1WarehouseOpen; anim = level1WarehouseAnim; doorCol = level1WarehouseDoorCollider;
        }
        else
        {
            isLevel2WarehouseOpen = !isLevel2WarehouseOpen;
            open = isLevel2WarehouseOpen; anim = level2WarehouseAnim; doorCol = level2WarehouseDoorCollider;
        }

        anim.Play(open ? "WareHOUSEOPENNN" : "WareHOUSECLOSEEE");
        if (doorCol != null) doorCol.enabled = !open;

        GameEvents.DoorToggled(id, open);
    }

    // ------------------------- Level progress -------------------------
    private void CheckLevel1Progress()
    {
        int killed = CountInactiveOrDestroyedObjects(level1Enemies);
        int saved = CountInactiveOrDestroyedObjects(level1Villagers);

        if (IsLevelDone(level1Enemies, level1Villagers, killed, saved))
        {
            isLevel1Cleared = true;
            UpdateLevelState();
            PauseForPanel();
            GameEvents.LevelCleared(1);
        }

        PushStatus(BuildStatus("<b>[LEVEL 1]</b>", level1Enemies, level1Villagers, killed, saved));
    }

    private void CheckLevel2Progress()
    {
        int killed = CountInactiveOrDestroyedObjects(level2Enemies);
        int saved = CountInactiveOrDestroyedObjects(level2Villagers);

        if (IsLevelDone(level2Enemies, level2Villagers, killed, saved))
        {
            isLevel2Cleared = true;
            PushStatus("<b>VICTORY!</b>\nAll Levels Cleared!");
            PauseForPanel();
            GameEvents.Victory();
            return;
        }

        PushStatus(BuildStatus("<b>[LEVEL 2 UNLOCKED]</b>", level2Enemies, level2Villagers, killed, saved));
    }

    private bool IsLevelDone(GameObject[] enemies, GameObject[] villagers, int killed, int saved)
    {
        bool enemiesExist = enemies != null && enemies.Length > 0;
        bool villagersExist = villagers != null && villagers.Length > 0;

        bool enemiesCleared = !enemiesExist || killed >= enemies.Length;
        bool villagersCleared = !villagersExist || saved >= villagers.Length;

        return enemiesCleared && villagersCleared && (enemiesExist || villagersExist);
    }

    private string BuildStatus(string header, GameObject[] enemies, GameObject[] villagers, int killed, int saved)
    {
        string t = header;
        if (enemies != null && enemies.Length > 0) t += $"\nEnemies Killed: {killed}/{enemies.Length}";
        if (villagers != null && villagers.Length > 0) t += $"\nVillagers Saved: {saved}/{villagers.Length}";
        return t;
    }

    // Only raise the event when the text actually changes (no per-frame spam)
    private void PushStatus(string text)
    {
        if (text == lastStatusText) return;
        lastStatusText = text;
        GameEvents.StatusTextChanged(text);
    }

    private int CountInactiveOrDestroyedObjects(GameObject[] array)
    {
        if (array == null) return 0;
        int count = 0;
        foreach (GameObject obj in array)
            if (obj == null || !obj.activeSelf) count++;
        return count;
    }

    private void UpdateLevelState()
    {
        if (level2Collider != null) level2Collider.enabled = !isLevel1Cleared;
    }

    public void InflictLaserDamage()
    {
        if (playerTransform == null) return;
        PlayerHealth hp = playerTransform.GetComponent<PlayerHealth>();
        if (hp != null) hp.TakeContinuousDamage(10);
    }
}