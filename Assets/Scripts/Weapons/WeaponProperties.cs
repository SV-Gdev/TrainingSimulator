using System.Collections;
using UnityEngine;

public enum WeaponCategory
{
    Firearm,
    Throwable,
    Melee
}

public class WeaponProperties : MonoBehaviour
{
    [Header("Weapon Identity")]
    public WeaponCategory category = WeaponCategory.Firearm;

    [Header("Weapon Data")]
    public WeaponData weaponData;
    public bool SemiAuto;
    public float damage = 20;
    public float firerate = 0.2f;

    [Header("Firearm Properties")]
    public Transform BarrelPos;

    [Header("Throwable Properties")]
    public GameObject throwablePrefab;
    public float throwForce = 15f;
    public float throwUpwardForce = 5f;

    [Header("Animation (the player plays these)")]
    [Tooltip("Animator trigger the player fires when reloading this weapon. Leave empty = instant reload, no animation.")]
    public string reloadTrigger = "Reload";
    [Tooltip("Animator layer index the reload clip lives on.")]
    public int reloadLayer = 1;
    [Tooltip("Seconds until the ammo is actually refilled (match your reload clip length).")]
    public float reloadDuration = 1.5f;
    [Tooltip("Animator trigger the player fires when using this weapon (e.g. 'Toss' for grenades). Ignored for firearms.")]
    public string useTrigger = "Toss";

    [Header("Shared Prefabs & Audio")]
    public GameObject bulletPrefab;
    public AudioClip GunShot;
    public AudioSource audioSource;

    [Header("IK Hands Positioning")]
    public Transform leftHandTarget;
    public Transform leftHandHint;

    [Header("Components")]
    public weaponAmmo Ammo;

    private bool isReloading;
    private Coroutine reloadRoutine;

    public bool IsReloading => isReloading;

    private void OnEnable()
    {
        GameEvents.OnWeaponActionRequested += HandleAction;
    }

    private void OnDisable()
    {
        GameEvents.OnWeaponActionRequested -= HandleAction;

        if (reloadRoutine != null) StopCoroutine(reloadRoutine);
        reloadRoutine = null;
        isReloading = false;
    }

    private void HandleAction(WeaponProperties target, WeaponAction action)
    {
        if (target != this) return;  

        switch (action)
        {
            case WeaponAction.Reload: TryReload(); break;
            case WeaponAction.Use: TryUse(); break;
        }
    }

    private void TryReload()
    {
        if (category != WeaponCategory.Firearm) return;
        if (isReloading) return;
        if (Ammo == null || Ammo.currentAmmo >= Ammo.clipSize || Ammo.extraAmmo <= 0) return;

        if (string.IsNullOrEmpty(reloadTrigger))
        {
            Ammo.Reload();
            return;
        }

        isReloading = true;
        GameEvents.PlayerAnimationRequested(reloadTrigger, reloadLayer, reloadDuration);  
        reloadRoutine = StartCoroutine(FinishReload());
    }

    private IEnumerator FinishReload()
    {
        yield return new WaitForSeconds(reloadDuration);

        if (Ammo != null) Ammo.Reload();
        isReloading = false;
        reloadRoutine = null;
    }

    private void TryUse()
    {
        if (category == WeaponCategory.Firearm) return;
        if (string.IsNullOrEmpty(useTrigger)) return;

        GameEvents.PlayerAnimationRequested(useTrigger, -1, 0f);
    }
}