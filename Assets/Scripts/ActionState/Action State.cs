using UnityEngine;

public class ActionState : MonoBehaviour
{
    ActionBase currentState;

    public ReloadState Reload = new ReloadState();
    public DefaultState Default = new DefaultState();
    public TossGrenadeState TossGrenade = new TossGrenadeState();

    [HideInInspector] public WeaponProperties currentProps;
    [HideInInspector] public WeaponManager currentWeapon;
    [HideInInspector] public weaponAmmo Ammo;
    [HideInInspector] public Animator anim;

    [Header("UI Reference")]
    public GameObject ammoUIPanel;

    [Header("Settings")]
    [Tooltip("If the toss animation never finishes (and never launches the grenade), allow another click after this many seconds.")]
    [SerializeField] private float tossRetrySeconds = 2f;

    WeaponManager weaponManager;
    float tossStartTime;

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
        if (currentProps == null)
        {
            HideAmmoPanel();
            return;
        }

        if (currentProps.category == WeaponCategory.Throwable)
        {
            HideAmmoPanel();

            bool stuck = currentState == TossGrenade && Time.time - tossStartTime > tossRetrySeconds;

            if (Input.GetMouseButtonDown(0) && (currentState != TossGrenade || stuck))
            {
                tossStartTime = Time.time;
                SwitchState(TossGrenade);
            }
            return;
        }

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

    public void SetWeapon(WeaponProperties props)
    {
        currentProps = props;

        bool isFirearm = props != null && props.category == WeaponCategory.Firearm;

        currentWeapon = isFirearm ? weaponManager : null;
        Ammo = props != null ? props.Ammo : null;

        if (ammoUIPanel != null)
            ammoUIPanel.SetActive(isFirearm && Ammo != null);

        if (currentState != null && currentState != Default)
            SwitchState(Default);
    }

    public void LaunchGrenadeEvent()
    {
        WeaponSwap swapper = GetComponent<WeaponSwap>();
        if (swapper != null) swapper.LaunchGrenade();
    }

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