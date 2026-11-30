using System;
using UnityEngine;


public static class GameEvents
{
  
    public static event Action<int> OnEnemyKilled;         
    public static event Action<int> OnScoreChanged;        
    public static void EnemyKilled(int points) => OnEnemyKilled?.Invoke(points);
    public static void ScoreChanged(int total) => OnScoreChanged?.Invoke(total);

    
    public static event Action<string> OnWeaponPickedUp;                
    public static event Action<string, bool> OnWeaponChanged;           
    public static event Action<int, int> OnAmmoChanged;                 
    public static void WeaponPickedUp(string name) => OnWeaponPickedUp?.Invoke(name);
    public static void WeaponChanged(string name, bool hasWeapon) => OnWeaponChanged?.Invoke(name, hasWeapon);
    public static void AmmoChanged(int current, int extra) => OnAmmoChanged?.Invoke(current, extra);

   
    public static event Action<string> OnStatusTextChanged;  
    public static event Action<int> OnLevelCleared;           
    public static event Action OnVictory;
    public static void StatusTextChanged(string text) => OnStatusTextChanged?.Invoke(text);
    public static void LevelCleared(int level) => OnLevelCleared?.Invoke(level);
    public static void Victory() => OnVictory?.Invoke();

    
    public static event Action<int, bool> OnDoorToggled;      
    public static event Action<string> OnHintMessage;         
    public static void DoorToggled(int id, bool open) => OnDoorToggled?.Invoke(id, open);
    public static void HintMessage(string msg) => OnHintMessage?.Invoke(msg);

    
    public static event Action<Vector3, Vector3, GameObject> OnBulletHit;  
    public static void BulletHit(Vector3 point, Vector3 normal, GameObject hit) => OnBulletHit?.Invoke(point, normal, hit);

    public static event Action<Vector3, float> OnGrenadeExploded;
    public static void GrenadeExploded(Vector3 pos, float radius) => OnGrenadeExploded?.Invoke(pos, radius);

    
    public static event Action<string> OnTutorialTextChanged;  
    public static void TutorialTextChanged(string text) => OnTutorialTextChanged?.Invoke(text);

   
    public static event Action<ItemSO[]> OnInventoryChanged;
    
    public static event Action<bool> OnInventoryToggled;
    
    public static event Action<GameObject> OnItemPickupRequested;            
    public static event Action<int, int> OnInventoryMoveRequested;           
    public static event Action<int, Vector2> OnInventoryDropRequested;      
    public static event Action OnInventoryRefreshRequested;                  
    public static void InventoryChanged(ItemSO[] items) => OnInventoryChanged?.Invoke(items);
    public static void InventoryToggled(bool open) => OnInventoryToggled?.Invoke(open);
    public static void ItemPickupRequested(GameObject worldItem) => OnItemPickupRequested?.Invoke(worldItem);
    public static void InventoryMoveRequested(int from, int to) => OnInventoryMoveRequested?.Invoke(from, to);
    public static void InventoryDropRequested(int slot, Vector2 screenPos) => OnInventoryDropRequested?.Invoke(slot, screenPos);
    public static void InventoryRefreshRequested() => OnInventoryRefreshRequested?.Invoke();

   
    public static event Action<GameState, GameState> OnGameStateChanged;   
    public static void GameStateChanged(GameState previous, GameState next) => OnGameStateChanged?.Invoke(previous, next);

    
    public static event Action<WeaponProperties> OnCurrentWeaponChanged;
   
    public static event Action<WeaponProperties, WeaponAction> OnWeaponActionRequested;
   
    public static event Action<string, int, float> OnPlayerAnimationRequested;
    public static void CurrentWeaponChanged(WeaponProperties weapon) => OnCurrentWeaponChanged?.Invoke(weapon);
    public static void WeaponActionRequested(WeaponProperties target, WeaponAction action) => OnWeaponActionRequested?.Invoke(target, action);
    public static void PlayerAnimationRequested(string trigger, int layer, float duration) => OnPlayerAnimationRequested?.Invoke(trigger, layer, duration);

    
    public static event Action OnGameSaved;
    public static void GameSaved() => OnGameSaved?.Invoke();

    
    public static event Action OnSaveRequested;
    public static event Action OnDontSaveRequested;
    public static event Action OnReturnToMenuRequested;
    public static void SaveRequested() => OnSaveRequested?.Invoke();
    public static void DontSaveRequested() => OnDontSaveRequested?.Invoke();
    public static void ReturnToMenuRequested() => OnReturnToMenuRequested?.Invoke();

  
    public static event Action<EnemyRegistration> OnEnemyRegisterRequested;
    public static event Action<GameObject> OnEnemyUnregisterRequested;
    public static event Action<GameObject, float> OnEnemyDamageRequested;                
    public static event Action<Vector3, float, float, float, GameObject> OnEnemyKnockbackRequested; 
    public static void EnemyRegisterRequested(EnemyRegistration r) => OnEnemyRegisterRequested?.Invoke(r);
    public static void EnemyUnregisterRequested(GameObject go) => OnEnemyUnregisterRequested?.Invoke(go);
    public static void EnemyDamageRequested(GameObject hit, float dmg) => OnEnemyDamageRequested?.Invoke(hit, dmg);
    public static void EnemyKnockbackRequested(Vector3 pos, float force, float radius, float upward, GameObject target = null)
        => OnEnemyKnockbackRequested?.Invoke(pos, force, radius, upward, target);

  
    public static event Action<GameObject, float, float> OnEnemyDamaged;  
    public static event Action<GameObject> OnEnemyDied;
    public static void EnemyDamaged(GameObject e, float health, float armor) => OnEnemyDamaged?.Invoke(e, health, armor);
    public static void EnemyDied(GameObject e) => OnEnemyDied?.Invoke(e);
}


public class EnemyRegistration
{
    public GameObject enemy;
    public bool isArmor;
    public float maxHealth = 100f;
    public float maxArmor = 0f;
    public int scoreValue = 10;
}


public enum WeaponAction
{
    Reload,
    Use      
}