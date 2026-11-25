using System;
using UnityEngine;

public class ItemPickable : MonoBehaviour
{
    // Kept only so existing subscribers (WeaponSwap) still compile. No longer raised:
    // InventoryManager adds the weapon to WeaponSwap itself when the item is really picked up.
#pragma warning disable CS0067
    public static event Action<GameObject> OnWeaponPickedUp;
#pragma warning restore CS0067

    public ItemSO itemScriptableObject;

    public void EnableGroundPhysics()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }

    public void DisablePhysicsInHand()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || itemScriptableObject == null) return;

        if (itemScriptableObject.equippedWeaponPrefab == null)
        {
            Debug.LogError($"[Pickup Error] There is no Equipped Weapon Prefab assigned inside the ScriptableObject: {itemScriptableObject.name}!");
            return;
        }

        // InventoryManager listens: checks if already owned / inventory full, adds the item, destroys this object.
        GameEvents.ItemPickupRequested(gameObject);
    }
}