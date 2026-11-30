using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : Singleton<GameManager>
{
    [Header("Scene")]
    [SerializeField] private string mainSceneName = "Main Menu Scene";

    [Header("Player")]
    public Transform playerTransform;  

    [Header("Debug")]
    [SerializeField] private GameState currentState = GameState.Playing;  

    public GameState CurrentState => currentState;
    public bool IsPlaying => currentState == GameState.Playing;

    private void OnEnable()
    {
        GameEvents.OnLevelCleared += HandleLevelCleared;
        GameEvents.OnVictory += HandleVictory;
        GameEvents.OnSaveRequested += HandleSaveRequested;
        GameEvents.OnDontSaveRequested += HandleDontSaveRequested;
        GameEvents.OnReturnToMenuRequested += HandleReturnToMenu;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelCleared -= HandleLevelCleared;
        GameEvents.OnVictory -= HandleVictory;
        GameEvents.OnSaveRequested -= HandleSaveRequested;
        GameEvents.OnDontSaveRequested -= HandleDontSaveRequested;
        GameEvents.OnReturnToMenuRequested -= HandleReturnToMenu;
    }

    private void Start()
    {
       
        ApplyState(currentState);
    }

   
    public void SetState(GameState newState)
    {
        if (newState == currentState) return;

        GameState previous = currentState;
        currentState = newState;

        ApplyState(newState);
        GameEvents.GameStateChanged(previous, newState);
    }

   
    private void ApplyState(GameState state)
    {
        switch (state)
        {
            case GameState.LevelCleared:
            case GameState.Victory:
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;

            case GameState.Playing:
            case GameState.Loading:
            default:
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;
        }
    }

   
    private void HandleLevelCleared(int level)
    {
        if (currentState == GameState.Playing) SetState(GameState.LevelCleared);
    }

    private void HandleVictory()
    {
        if (currentState == GameState.Playing) SetState(GameState.Victory);
    }

  
    private void HandleSaveRequested()
    {
        if (currentState == GameState.Loading) return;

        if (DataPersistenceManager.Instance != null)
        {
            DataPersistenceManager.Instance.SaveGame();
            GameEvents.GameSaved();
        }

        if (currentState == GameState.LevelCleared) SetState(GameState.Playing);
    }

    private void HandleDontSaveRequested()
    {
        if (currentState == GameState.LevelCleared) SetState(GameState.Playing);
    }

    private void HandleReturnToMenu()
    {
        if (currentState == GameState.Loading) return;

        SetState(GameState.Loading);
        SceneManager.LoadScene(mainSceneName);
    }

    
    public void InflictLaserDamage()
    {
        if (playerTransform == null) return;
        PlayerHealth hp = playerTransform.GetComponent<PlayerHealth>();
        if (hp != null) hp.TakeContinuousDamage(10);
    }
}