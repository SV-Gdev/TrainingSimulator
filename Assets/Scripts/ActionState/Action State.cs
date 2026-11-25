using UnityEngine;

/// <summary>
/// The player's action state machine (default / reload / toss).
/// The player always knows what it is holding (currentProps) and the WEAPON decides
/// which animation to play (WeaponProperties.reloadTrigger / useTrigger / reloadLayer).
/// WeaponSwap tells this script what is equipped via SetWeapon(...).
/// </summary>
public class ActionState : MonoBehaviour
{
    ActionBase currentState;

    public ReloadState Reload = new ReloadState();
    public DefaultState Default = new DefaultState();
    public TossGrenadeState TossGrenade = new TossGrenadeState();

    /// <summary>Whatever the player is holding right now (gun, grenade, melee). Null = empty hands.</summary>
    [HideInInspector] public WeaponProperties currentProps;

    /// <summary>Gun controller. Only set while a firearm is held (null for grenades / melee / nothing).</summary>
    [HideInInspector] public WeaponManager currentWeapon;

    [HideInInspector] public weaponAmmo Ammo;
    [HideInInspector] public Animator anim;

    [Header("UI Reference")]
    public GameObject ammoUIPanel;

    WeaponManager weaponManager;

    void Awake()
    {
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();
        weaponManager = GetComponent<WeaponManager>();
    }

    void Start()
    {
        SwitchState(Default);
    }

    void Update()
    {
        // Empty hands
        if (currentProps == null)
        {
            HideAmmoPanel();
            return;
        }

        // Throwable: no ammo UI, click plays whatever animation the weapon asks for
        if (currentProps.category == WeaponCategory.Throwable)
        {
            HideAmmoPanel();

            if (Input.GetMouseButtonDown(0) && currentState != TossGrenade)
                SwitchState(TossGrenade);
            return;
        }

        // Guns need ammo to run the reload logic
        if (Ammo == null)
        {
            HideAmmoPanel();
            return;
        }

        if (currentState != null)
            currentState.UpdateState(this);
    }

    public void SwitchState(ActionBase state)
    {
        currentState = state;
        currentState.EnterState(this);
    }

    /// <summary>
    /// Called by WeaponSwap whenever the held weapon changes (pass null for empty hands).
    /// </summary>
    public void SetWeapon(WeaponProperties props)
    {
        currentProps = props;

        bool isFirearm = props != null && props.category == WeaponCategory.Firearm;

        currentWeapon = isFirearm ? weaponManager : null;
        Ammo = props != null ? props.Ammo : null;

        if (ammoUIPanel != null)
            ammoUIPanel.SetActive(isFirearm && Ammo != null);

        // New weapon = fresh state (also un-sticks Toss / Reload after a swap or a throw)
        if (currentState != null && currentState != Default)
            SwitchState(Default);
    }

    // ---------- Animation events ----------

    /// <summary>Animation event on the toss clip. WeaponSwap owns the throwing logic.</summary>
    public void LaunchGrenadeEvent()
    {
        WeaponSwap swapper = GetComponent<WeaponSwap>();
        if (swapper != null) swapper.LaunchGrenade();
    }

    /// <summary>Animation event at the end of the reload clip.</summary>
    public void WeaponReloaded()
    {
        if (Ammo != null) Ammo.Reload();
        SwitchState(Default);
    }

    void HideAmmoPanel()
    {
        if (ammoUIPanel != null && ammoUIPanel.activeSelf)
            ammoUIPanel.SetActive(false);
    }
}