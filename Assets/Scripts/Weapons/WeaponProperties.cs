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
    [Tooltip("Animator trigger the player fires when using this weapon (e.g. 'Toss' for grenades).")]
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
}