using UnityEngine;


public class weaponAmmo : MonoBehaviour
{
    [Header("Ammo Settings")]
    public int clipSize = 30;
    public int extraAmmo = 90;
    public int currentAmmo;

    void Start()
    {
        currentAmmo = clipSize;
        RaiseAmmoChanged();
    }

    public void RaiseAmmoChanged() => GameEvents.AmmoChanged(currentAmmo, extraAmmo);

    public void UseAmmo(int amount)
    {
        if (currentAmmo <= 0) return;
        currentAmmo = Mathf.Clamp(currentAmmo - amount, 0, clipSize);
        RaiseAmmoChanged();
    }

    public bool CanShoot() => currentAmmo > 0;

    public void Reload()
    {
        if (currentAmmo == clipSize || extraAmmo == 0) return;

        int toReload = Mathf.Min(clipSize - currentAmmo, extraAmmo);
        currentAmmo += toReload;
        extraAmmo -= toReload;
        RaiseAmmoChanged();
    }

    public void AddAmmo(int amount)
    {
        extraAmmo += amount;
        RaiseAmmoChanged();
    }
}