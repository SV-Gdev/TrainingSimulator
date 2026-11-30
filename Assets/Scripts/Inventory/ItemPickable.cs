using System;
using UnityEngine;

public class ItemPickable : MonoBehaviour
{
   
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
            return;
        }

      
        GameEvents.ItemPickupRequested(gameObject);
    }
}