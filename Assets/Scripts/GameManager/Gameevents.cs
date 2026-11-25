using System;
using UnityEngine;

/// <summary>
/// Central event hub. Gameplay scripts RAISE events, UIManager (and others) LISTEN.
/// Always unsubscribe in OnDisable - static events survive scene reloads.
/// </summary>
public static class GameEvents
{
    // ---------- Score ----------
    public static event Action<int> OnEnemyKilled;          // points for the kill
    public static event Action<int> OnScoreChanged;         // new total score
    public static void EnemyKilled(int points) => OnEnemyKilled?.Invoke(points);
    public static void ScoreChanged(int total) => OnScoreChanged?.Invoke(total);

    // ---------- Weapons / Ammo ----------
    public static event Action<string> OnWeaponPickedUp;                 // display name
    public static event Action<string, bool> OnWeaponChanged;            // display name, hasWeapon
    public static event Action<int, int> OnAmmoChanged;                  // current, extra
    public static void WeaponPickedUp(string name) => OnWeaponPickedUp?.Invoke(name);
    public static void WeaponChanged(string name, bool hasWeapon) => OnWeaponChanged?.Invoke(name, hasWeapon);
    public static void AmmoChanged(int current, int extra) => OnAmmoChanged?.Invoke(current, extra);

    // ---------- Level / Game flow ----------
    public static event Action<string> OnStatusTextChanged;   // "Enemies Killed: 2/5" etc.
    public static event Action<int> OnLevelCleared;           // level number
    public static event Action OnVictory;
    public static void StatusTextChanged(string text) => OnStatusTextChanged?.Invoke(text);
    public static void LevelCleared(int level) => OnLevelCleared?.Invoke(level);
    public static void Victory() => OnVictory?.Invoke();

    // ---------- Doors / Hints ----------
    public static event Action<int, bool> OnDoorToggled;      // warehouse id, isOpen
    public static event Action<string> OnHintMessage;         // "You need the Key..."
    public static void DoorToggled(int id, bool open) => OnDoorToggled?.Invoke(id, open);
    public static void HintMessage(string msg) => OnHintMessage?.Invoke(msg);

    // ---------- Combat feedback ----------
    public static event Action<Vector3, Vector3, GameObject> OnBulletHit;   // point, normal, hit object
    public static void BulletHit(Vector3 point, Vector3 normal, GameObject hit) => OnBulletHit?.Invoke(point, normal, hit);

    public static event Action<Vector3, float> OnGrenadeExploded;           // position, radius
    public static void GrenadeExploded(Vector3 pos, float radius) => OnGrenadeExploded?.Invoke(pos, radius);

    // ---------- Tutorial ----------
    public static event Action<string> OnTutorialTextChanged;   // persistent guide text ("" clears it)
    public static void TutorialTextChanged(string text) => OnTutorialTextChanged?.Invoke(text);

    // ---------- Inventory ----------
    // OUT (InventoryManager -> UI): full snapshot of slot contents (null = empty)
    public static event Action<ItemSO[]> OnInventoryChanged;
    // OUT (InventoryUI -> anyone): inventory panel opened / closed
    public static event Action<bool> OnInventoryToggled;
    // IN (-> InventoryManager)
    public static event Action<GameObject> OnItemPickupRequested;            // world item that was touched / interacted with
    public static event Action<int, int> OnInventoryMoveRequested;           // from slot, to slot (swap)
    public static event Action<int, Vector2> OnInventoryDropRequested;       // slot, screen position to drop at
    public static event Action OnInventoryRefreshRequested;                  // re-check items against WeaponSwap (e.g. grenade used)
    public static void InventoryChanged(ItemSO[] items) => OnInventoryChanged?.Invoke(items);
    public static void InventoryToggled(bool open) => OnInventoryToggled?.Invoke(open);
    public static void ItemPickupRequested(GameObject worldItem) => OnItemPickupRequested?.Invoke(worldItem);
    public static void InventoryMoveRequested(int from, int to) => OnInventoryMoveRequested?.Invoke(from, to);
    public static void InventoryDropRequested(int slot, Vector2 screenPos) => OnInventoryDropRequested?.Invoke(slot, screenPos);
    public static void InventoryRefreshRequested() => OnInventoryRefreshRequested?.Invoke();

    // ---------- Save ----------
    public static event Action OnGameSaved;
    public static void GameSaved() => OnGameSaved?.Invoke();

    // ---------- UI -> Game requests (buttons) ----------
    public static event Action OnSaveRequested;
    public static event Action OnDontSaveRequested;
    public static event Action OnReturnToMenuRequested;
    public static void SaveRequested() => OnSaveRequested?.Invoke();
    public static void DontSaveRequested() => OnDontSaveRequested?.Invoke();
    public static void ReturnToMenuRequested() => OnReturnToMenuRequested?.Invoke();

    // ---------- Enemies (requests IN, results OUT) ----------
    // IN: anything can ask the health system to do something
    public static event Action<EnemyRegistration> OnEnemyRegisterRequested;
    public static event Action<GameObject> OnEnemyUnregisterRequested;
    public static event Action<GameObject, float> OnEnemyDamageRequested;                 // hit object, damage
    public static event Action<Vector3, float, float, float, GameObject> OnEnemyKnockbackRequested; // pos, force, radius, upward, target
    public static void EnemyRegisterRequested(EnemyRegistration r) => OnEnemyRegisterRequested?.Invoke(r);
    public static void EnemyUnregisterRequested(GameObject go) => OnEnemyUnregisterRequested?.Invoke(go);
    public static void EnemyDamageRequested(GameObject hit, float dmg) => OnEnemyDamageRequested?.Invoke(hit, dmg);
    public static void EnemyKnockbackRequested(Vector3 pos, float force, float radius, float upward, GameObject target = null)
        => OnEnemyKnockbackRequested?.Invoke(pos, force, radius, upward, target);

    // OUT: results other systems can react to (health bars, sound, VFX, quests...)
    public static event Action<GameObject, float, float> OnEnemyDamaged;  // enemy, health, armor
    public static event Action<GameObject> OnEnemyDied;
    public static void EnemyDamaged(GameObject e, float health, float armor) => OnEnemyDamaged?.Invoke(e, health, armor);
    public static void EnemyDied(GameObject e) => OnEnemyDied?.Invoke(e);
}

/// <summary>Everything the health system needs to know about a new enemy.</summary>
public class EnemyRegistration
{
    public GameObject enemy;
    public bool isArmor;
    public float maxHealth = 100f;
    public float maxArmor = 0f;
    public int scoreValue = 10;
}