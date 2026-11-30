using System;
using System.Collections.Generic;
using UnityEngine;

public class TutorialText : MonoBehaviour
{
    public enum TriggerType
    {
        WeaponPickedUp,   
        DoorOpened,       
        LevelCleared,    
        Victory
    }

    [Serializable]
    public class TutorialStep
    {
        public string label = "Step";
        public TriggerType trigger;
        [Tooltip("WeaponPickedUp only: part of the item name, e.g. 'Key'. Empty = any item.")]
        public string nameContains = "";
        [Tooltip("DoorOpened / LevelCleared only: warehouse or level number. 0 = any.")]
        public int id = 0;
        [TextArea] public string message = "";
    }

    [Header("Text shown at game start")]
    [SerializeField, TextArea] private string startMessage = "Find the key";

    [Header("Steps (in order)")]
    [SerializeField]
    private List<TutorialStep> steps = new List<TutorialStep>
    {
        new TutorialStep { label = "Picked up key",   trigger = TriggerType.WeaponPickedUp, nameContains = "Key", message = "Enter the warehouse" },
        new TutorialStep { label = "Cleared level 1", trigger = TriggerType.LevelCleared,   id = 1,               message = "Go the other way around and bounce on the platform" },
    };

    private int currentIndex = -1;

    private void OnEnable()
    {
        GameEvents.OnWeaponPickedUp += HandleWeaponPickedUp;
        GameEvents.OnDoorToggled += HandleDoorToggled;
        GameEvents.OnLevelCleared += HandleLevelCleared;
        GameEvents.OnVictory += HandleVictory;
    }

    private void OnDisable()
    {
        GameEvents.OnWeaponPickedUp -= HandleWeaponPickedUp;
        GameEvents.OnDoorToggled -= HandleDoorToggled;
        GameEvents.OnLevelCleared -= HandleLevelCleared;
        GameEvents.OnVictory -= HandleVictory;
    }

    private void Start()
    {
        GameEvents.TutorialTextChanged(startMessage);
    }

    private void HandleWeaponPickedUp(string itemName) => Evaluate(TriggerType.WeaponPickedUp, itemName, 0);
    private void HandleDoorToggled(int doorId, bool open) { if (open) Evaluate(TriggerType.DoorOpened, "", doorId); }
    private void HandleLevelCleared(int level) => Evaluate(TriggerType.LevelCleared, "", level);
    private void HandleVictory() => Evaluate(TriggerType.Victory, "", 0);

    private void Evaluate(TriggerType type, string itemName, int id)
    {
        for (int i = currentIndex + 1; i < steps.Count; i++)
        {
            if (!Matches(steps[i], type, itemName, id)) continue;

            currentIndex = i;
            GameEvents.TutorialTextChanged(steps[i].message);   
            return;
        }
    }

    private bool Matches(TutorialStep step, TriggerType type, string itemName, int id)
    {
        if (step.trigger != type) return false;

        if (!string.IsNullOrEmpty(step.nameContains) &&
            (itemName == null || itemName.IndexOf(step.nameContains, StringComparison.OrdinalIgnoreCase) < 0))
            return false;

        if (step.id != 0 && step.id != id) return false;

        return true;
    }
}