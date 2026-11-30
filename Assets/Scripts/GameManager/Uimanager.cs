using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIManager : Singleton<UIManager>
{
    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private float hintDuration = 2.5f;

    [Header("Which temporary hints are allowed to appear")]
    [SerializeField] private bool showPickupHint = false;  
    [SerializeField] private bool showDoorHint = false;    
    [SerializeField] private bool showSavedHint = true;     

    [Header("Weapon HUD")]
    [SerializeField] private GameObject ammoPanel;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text weaponNameText;

    [Header("Panels")]
    [SerializeField] private GameObject levelClearedPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("Buttons")]
    [SerializeField] private Button saveButton;
    [SerializeField] private Button dontSaveButton;
    [SerializeField] private Button returnToMainMenuButton;

    private Coroutine hintRoutine;
    private string tutorialMessage = "";   

    private void OnEnable()
    {
        GameEvents.OnScoreChanged += HandleScore;
        GameEvents.OnAmmoChanged += HandleAmmo;
        GameEvents.OnWeaponChanged += HandleWeaponChanged;
        GameEvents.OnWeaponPickedUp += HandleWeaponPickedUp;
        GameEvents.OnStatusTextChanged += HandleStatus;
        GameEvents.OnLevelCleared += HandleLevelCleared;
        GameEvents.OnVictory += HandleVictory;
        GameEvents.OnDoorToggled += HandleDoor;
        GameEvents.OnHintMessage += ShowHint;
        GameEvents.OnTutorialTextChanged += HandleTutorialText;
        GameEvents.OnGameSaved += HandleGameSaved;
        GameEvents.OnSaveRequested += HidePanels;
        GameEvents.OnDontSaveRequested += HidePanels;
    }

    private void OnDisable()
    {
        GameEvents.OnScoreChanged -= HandleScore;
        GameEvents.OnAmmoChanged -= HandleAmmo;
        GameEvents.OnWeaponChanged -= HandleWeaponChanged;
        GameEvents.OnWeaponPickedUp -= HandleWeaponPickedUp;
        GameEvents.OnStatusTextChanged -= HandleStatus;
        GameEvents.OnLevelCleared -= HandleLevelCleared;
        GameEvents.OnVictory -= HandleVictory;
        GameEvents.OnDoorToggled -= HandleDoor;
        GameEvents.OnHintMessage -= ShowHint;
        GameEvents.OnTutorialTextChanged -= HandleTutorialText;
        GameEvents.OnGameSaved -= HandleGameSaved;
        GameEvents.OnSaveRequested -= HidePanels;
        GameEvents.OnDontSaveRequested -= HidePanels;
    }

    private void Start()
    {
       
        if (saveButton) saveButton.onClick.AddListener(GameEvents.SaveRequested);
        if (dontSaveButton) dontSaveButton.onClick.AddListener(GameEvents.DontSaveRequested);
        if (returnToMainMenuButton) returnToMainMenuButton.onClick.AddListener(GameEvents.ReturnToMenuRequested);

        HidePanels();
        if (ammoPanel) ammoPanel.SetActive(false);
        if (hintText) hintText.text = tutorialMessage;  
    }

    
    private void HandleScore(int total)
    {
        if (scoreText) scoreText.text = $"Score: {total}";
    }

    private void HandleAmmo(int current, int extra)
    {
        if (ammoText) ammoText.text = $"{current} / {extra}";
    }

    private void HandleWeaponChanged(string weaponName, bool hasWeapon)
    {
        if (weaponNameText) weaponNameText.text = hasWeapon ? weaponName : "";
        if (ammoPanel) ammoPanel.SetActive(hasWeapon);
    }

    private void HandleWeaponPickedUp(string weaponName)
    {
        if (showPickupHint) ShowHint($"Picked up: {weaponName}");
    }

    private void HandleStatus(string text)
    {
        if (statusText) statusText.text = text;
    }

    private void HandleLevelCleared(int level)
    {
        if (levelClearedPanel) levelClearedPanel.SetActive(true);
    }

    private void HandleVictory()
    {
        if (victoryPanel) victoryPanel.SetActive(true);
    }

    private void HandleDoor(int id, bool open)
    {
        if (showDoorHint) ShowHint($"Warehouse {id} {(open ? "opened" : "closed")}");
    }

    private void HandleGameSaved()
    {
        if (showSavedHint) ShowHint("Game Saved");
    }

   
    private void HandleTutorialText(string text)
    {
        tutorialMessage = text ?? "";
        if (hintText != null && hintRoutine == null) hintText.text = tutorialMessage;
    }

    private void HidePanels()
    {
        if (levelClearedPanel) levelClearedPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(false);
    }

    private void ShowHint(string msg)
    {
        if (hintText == null) return;
        if (hintRoutine != null) StopCoroutine(hintRoutine);
        hintRoutine = StartCoroutine(HintRoutine(msg));
    }

    private IEnumerator HintRoutine(string msg)
    {
        hintText.text = msg;
        yield return new WaitForSecondsRealtime(hintDuration);
        hintText.text = tutorialMessage;   
        hintRoutine = null;
    }
}