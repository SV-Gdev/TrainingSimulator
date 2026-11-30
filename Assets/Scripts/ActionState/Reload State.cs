using UnityEngine;

public class ReloadState : ActionBase
{
    public override void EnterState(ActionState actions)
    {
        WeaponProperties weapon = actions.currentProps;

       
        if (weapon == null || actions.anim == null || string.IsNullOrEmpty(weapon.reloadTrigger))
        {
            actions.WeaponReloaded();
            return;
        }

       
        actions.anim.SetLayerWeight(weapon.reloadLayer, 1f);
        actions.anim.SetTrigger(weapon.reloadTrigger);

    }

    public override void UpdateState(ActionState actions)
    {

    }
}