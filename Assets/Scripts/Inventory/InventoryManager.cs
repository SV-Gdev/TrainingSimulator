using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Inventory DATA + save/load + weapon sync. No UI references at all.
/// LISTENS: OnItemPickupRequested / OnInventoryMoveRequested / OnInventoryDropRequested / OnInventoryRefreshRequested
/// RAISES:  OnInventoryChanged (snapshot for InventoryUI), HintMessage ("Inventory full")
/// </summary>
public class InventoryManager : MonoBehaviour, IDataPersistence
{
    [SerializeField] int slotCount = 20;
    [SerializeField] Camera cam;   // used to find where to drop an item in the world

    [Header("Save System")]
    [SerializeField] ItemSO[] allItems;

    ItemSO[] items;   // the actual inventory: one entry per slot, null = empty

    static readonly float[] RestorePassTimes = { 0.3f, 1.0f, 2.0f };
    const float MaxWaitForSwapper = 5f;

    bool pendingLoad = false;
    List<string> pendingItemNames = new List<string>();
    string pendingEquippedWeapon = "";
    float restoreElapsed = 0f;
    int restorePass = 0;

    void Awake()
    {
        items = new ItemSO[Mathf.Max(1, slotCount)];
    }

    void Start()
    {
        RaiseChanged();   // first snapshot for the UI
    }

    private void OnEnable()
    {
        if (DataPersistenceManager.Instance != null)
            DataPersistenceManager.Instance.RegisterDataPersistence(this);

        GameEvents.OnItemPickupRequested += ItemPicked;
        GameEvents.OnInventoryMoveRequested += HandleMove;
        GameEvents.OnInventoryDropRequested += HandleDrop;
        GameEvents.OnInventoryRefreshRequested += UpdateInventoryUI;
    }

    private void OnDisable()
    {
        if (DataPersistenceManager.Instance != null)
            DataPersistenceManager.Instance.UnregisterDataPersistence(this);

        GameEvents.OnItemPickupRequested -= ItemPicked;
        GameEvents.OnInventoryMoveRequested -= HandleMove;
        GameEvents.OnInventoryDropRequested -= HandleDrop;
        GameEvents.OnInventoryRefreshRequested -= UpdateInventoryUI;
    }

    void Update()
    {
        if (pendingLoad) TickRestore();
    }

    void RaiseChanged() => GameEvents.InventoryChanged(items);

    // ===================== Save / Load =====================
    public void SaveData(ref GameData data)
    {
        List<string> names = new List<string>();
        for (int i = 0; i < items.Length; i++)
            names.Add(items[i] != null ? items[i].name : "");

        MergeCarriedWeaponsIntoList(names);
        data.inventoryItemNames = names;
    }

    void MergeCarriedWeaponsIntoList(List<string> names)
    {
        WeaponSwap swapper = FindObjectOfType<WeaponSwap>(true);
        if (swapper == null) return;
        if (allItems == null || allItems.Length == 0) return;

        foreach (ItemSO item in allItems)
        {
            if (item == null || item.equippedWeaponPrefab == null) continue;

            int inHand = 0;
            foreach (GameObject w in swapper.equippedWeapons)
            {
                if (w != null && CleanName(w.name) == item.equippedWeaponPrefab.name) inHand++;
            }

            int inList = names.Count(n => n == item.name);

            for (int k = inList; k < inHand; k++)
            {
                int emptyIndex = names.IndexOf("");
                if (emptyIndex >= 0) names[emptyIndex] = item.name;
                else names.Add(item.name);
            }
        }
    }

    string CleanName(string objectName) => objectName.Replace("(Clone)", "").Trim();

    public void LoadData(GameData data)
    {
        pendingItemNames = data.inventoryItemNames != null
            ? new List<string>(data.inventoryItemNames)
            : new List<string>();

        pendingEquippedWeapon = data.equippedWeaponName ?? "";

        restoreElapsed = 0f;
        restorePass = 0;
        pendingLoad = true;
    }

    void TickRestore()
    {
        restoreElapsed += Time.unscaledDeltaTime;

        if (restorePass >= RestorePassTimes.Length)
        {
            pendingLoad = false;
            return;
        }

        if (restoreElapsed < RestorePassTimes[restorePass]) return;

        WeaponSwap swapper = FindObjectOfType<WeaponSwap>(true);
        bool swapperReady = swapper != null && swapper.isActiveAndEnabled;

        if (!swapperReady)
        {
            if (restoreElapsed < MaxWaitForSwapper) return;

            RestoreAll(null);
            pendingLoad = false;
            return;
        }

        if (restorePass == 0)
        {
            RestoreAll(swapper);

            if (!string.IsNullOrEmpty(pendingEquippedWeapon))
                swapper.EquipWeaponByName(pendingEquippedWeapon);
        }
        else
        {
            if (CountMissingWeapons(swapper) > 0)
            {
                RestoreAll(swapper);

                if (!string.IsNullOrEmpty(pendingEquippedWeapon))
                    swapper.EquipWeaponByName(pendingEquippedWeapon);
            }
        }

        restorePass++;
    }

    void RestoreAll(WeaponSwap swapper)
    {
        System.Array.Clear(items, 0, items.Length);

        Dictionary<string, int> seenCounts = new Dictionary<string, int>();
        HashSet<string> restoredItems = new HashSet<string>();

        for (int i = 0; i < pendingItemNames.Count && i < items.Length; i++)
        {
            string itemName = pendingItemNames[i];
            if (string.IsNullOrEmpty(itemName)) continue;

            ItemSO itemData = FindItemByName(itemName);
            if (itemData == null) continue;
            if (restoredItems.Contains(itemData.name)) continue;

            items[i] = itemData;
            restoredItems.Add(itemData.name);
            EnsureWeaponInSwapper(swapper, itemData, seenCounts);
        }

        RaiseChanged();
    }

    int CountMissingWeapons(WeaponSwap swapper)
    {
        Dictionary<string, int> needed = new Dictionary<string, int>();

        foreach (string n in pendingItemNames)
        {
            if (string.IsNullOrEmpty(n)) continue;

            ItemSO item = FindItemByName(n);
            if (item == null || item.equippedWeaponPrefab == null) continue;

            string key = item.equippedWeaponPrefab.name;
            needed.TryGetValue(key, out int count);
            needed[key] = count + 1;
        }

        int missing = 0;
        foreach (KeyValuePair<string, int> pair in needed)
        {
            int have = swapper.equippedWeapons.Count(w => w != null && CleanName(w.name) == pair.Key);
            if (have < pair.Value) missing += pair.Value - have;
        }
        return missing;
    }

    ItemSO FindItemByName(string searchKey)
    {
        if (allItems == null) return null;

        foreach (ItemSO item in allItems)
        {
            if (item != null && (item.name == searchKey || item.itemName == searchKey))
                return item;
        }
        return null;
    }

    void EnsureWeaponInSwapper(WeaponSwap swapper, ItemSO itemData, Dictionary<string, int> seenCounts)
    {
        if (swapper == null || itemData.equippedWeaponPrefab == null) return;

        string prefabName = itemData.equippedWeaponPrefab.name;

        seenCounts.TryGetValue(prefabName, out int seen);
        seenCounts[prefabName] = seen + 1;

        int existing = 0;
        foreach (GameObject w in swapper.equippedWeapons)
        {
            if (w != null && CleanName(w.name) == prefabName) existing++;
        }

        if (existing > seen) return;

        try
        {
            swapper.AddWeaponToInventory(itemData.equippedWeaponPrefab);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Inventory] Failed to give '{prefabName}' to WeaponSwap: {e}");
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Fill Item Database From Project")]
    void FillItemDatabase()
    {
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:ItemSO");
        allItems = guids
            .Select(g => UnityEditor.AssetDatabase.LoadAssetAtPath<ItemSO>(UnityEditor.AssetDatabase.GUIDToAssetPath(g)))
            .Where(item => item != null)
            .ToArray();

        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif

    // ===================== Queries =====================
    public bool HasItem(ItemSO itemData)
    {
        if (itemData == null || items == null) return false;

        foreach (ItemSO held in items)
        {
            if (held == null) continue;
            if (held.name == itemData.name || held.itemName == itemData.itemName) return true;
        }
        return false;
    }

    int FirstEmptySlot()
    {
        for (int i = 0; i < items.Length; i++)
            if (items[i] == null) return i;
        return -1;
    }

    // ===================== Event handlers =====================
    // Public so existing callers (PlayerMovement) keep working; also fired by OnItemPickupRequested.
    public void ItemPicked(GameObject pickedItem)
    {
        if (pickedItem == null) return;

        ItemPickable pickable = pickedItem.GetComponent<ItemPickable>();
        if (pickable == null || pickable.itemScriptableObject == null) return;

        ItemSO itemData = pickable.itemScriptableObject;

        if (HasItem(itemData)) return;

        int slot = FirstEmptySlot();
        if (slot < 0)
        {
            GameEvents.HintMessage("Inventory full");
            return;
        }

        items[slot] = itemData;

        WeaponSwap swapper = FindObjectOfType<WeaponSwap>();
        if (swapper != null && itemData.equippedWeaponPrefab != null)
            swapper.AddWeaponToInventory(itemData.equippedWeaponPrefab);

        Destroy(pickedItem);
        RaiseChanged();
    }

    void HandleMove(int from, int to)
    {
        bool valid = from >= 0 && from < items.Length && to >= 0 && to < items.Length && from != to;
        if (valid)
        {
            ItemSO temp = items[from];
            items[from] = items[to];
            items[to] = temp;
        }
        RaiseChanged();   // always answer, so the UI re-syncs even if the move was invalid
    }

    void HandleDrop(int slot, Vector2 screenPos)
    {
        if (slot >= 0 && slot < items.Length && items[slot] != null)
        {
            ItemSO itemData = items[slot];

            if (itemData.equippedWeaponPrefab != null)
            {
                Camera c = cam != null ? cam : Camera.main;
                Vector3 spawnPosition = transform.position;

                if (c != null)
                {
                    Ray ray = c.ScreenPointToRay(screenPos);
                    if (Physics.Raycast(ray, out RaycastHit hit, 20f))
                        spawnPosition = hit.point + Vector3.up * 0.1f;
                    else
                        spawnPosition = c.transform.position + c.transform.forward * 2f;
                }

                GameObject newItem = Instantiate(itemData.equippedWeaponPrefab, spawnPosition, Quaternion.identity);
                ItemPickable pickable = newItem.GetComponent<ItemPickable>();
                if (pickable != null) pickable.itemScriptableObject = itemData;
            }

            items[slot] = null;
        }
        RaiseChanged();
    }

    // Removes inventory entries whose weapon no longer exists in WeaponSwap (e.g. grenade thrown).
    // Public name kept so WeaponSwap's existing call still works; GameEvents.InventoryRefreshRequested() does the same.
    public void UpdateInventoryUI()
    {
        WeaponSwap swapper = FindObjectOfType<WeaponSwap>();
        if (swapper == null) return;

        bool changed = false;

        for (int i = 0; i < items.Length; i++)
        {
            ItemSO itemData = items[i];
            if (itemData == null || !itemData.isWeapon || itemData.equippedWeaponPrefab == null) continue;

            string targetName = itemData.equippedWeaponPrefab.name;
            bool stillExists = false;

            foreach (GameObject weapon in swapper.equippedWeapons)
            {
                if (weapon != null && CleanName(weapon.name).Equals(targetName, System.StringComparison.OrdinalIgnoreCase))
                {
                    stillExists = true;
                    break;
                }
            }

            if (!stillExists)
            {
                items[i] = null;
                changed = true;
            }
        }

        if (changed) RaiseChanged();
    }
}