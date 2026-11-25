using UnityEngine;

public class ReloadState : ActionBase
{
    public override void EnterState(ActionState actions)
    {
        WeaponProperties weapon = actions.currentProps;

        // Weapon has no reload animation (or no animator): reload instantly instead of getting stuck
        if (weapon == null || actions.anim == null || string.IsNullOrEmpty(weapon.reloadTrigger))
        {
            actions.WeaponReloaded();
            return;
        }

        // The weapon tells the player which layer + trigger to use
        actions.anim.SetLayerWeight(weapon.reloadLayer, 1f);
        actions.anim.SetTrigger(weapon.reloadTrigger);

        Debug.Log($"[State Machine] Reload -> '{weapon.reloadTrigger}' requested by {weapon.name}");
    }

    public override void UpdateState(ActionState actions)
    {

    }
}