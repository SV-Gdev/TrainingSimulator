using UnityEngine;

public class TossGrenadeState : ActionBase
{
    public override void EnterState(ActionState actions)
    {
        WeaponProperties weapon = actions.currentProps;

        if (weapon == null || actions.anim == null || string.IsNullOrEmpty(weapon.useTrigger))
        {
            Debug.LogWarning("[State Machine] Toss requested but the held weapon has no 'useTrigger' or there is no Animator.");
            return;
        }

        // The weapon tells the player which animation to play
        actions.anim.ResetTrigger(weapon.useTrigger);
        actions.anim.SetTrigger(weapon.useTrigger);
    }

    public override void UpdateState(ActionState actions)
    {

    }
}