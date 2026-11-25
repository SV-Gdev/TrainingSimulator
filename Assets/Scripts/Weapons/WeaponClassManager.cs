using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WeaponClassManager : MonoBehaviour
{
    [SerializeField] TwoBoneIKConstraint leftHandIK;
    ActionState actions;

    public void SelectCurrentWeapon(WeaponManager weaponManager)
    {
        if (weaponManager == null || weaponManager.currentWeapon == null) return;

        if (actions == null) actions = GetComponent<ActionState>();

        // IK targets (these WeaponManager properties already read from currentWeapon)
        if (leftHandIK != null)
        {
            leftHandIK.data.target = weaponManager.leftHandTarget;
            leftHandIK.data.hint = weaponManager.leftHandHint;
        }

        // Pass the WeaponProperties, not the WeaponManager
        if (actions != null)
            actions.SetWeapon(weaponManager.currentWeapon);
    }
}