using UnityEngine;

/// <summary>Pure score logic + save/load. No UI references - UIManager listens to OnScoreChanged.</summary>
public class ScoreManager : MonoBehaviour, IDataPersistence
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score Settings")]
    [SerializeField] private int currentScore = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnEnemyKilled += AddScore;
    }

    private void Start()
    {
        if (DataPersistenceManager.Instance != null)
            DataPersistenceManager.Instance.RegisterDataPersistence(this);

        GameEvents.ScoreChanged(currentScore); // initial HUD value
    }

    private void OnDisable()
    {
        GameEvents.OnEnemyKilled -= AddScore;

        if (DataPersistenceManager.Instance != null)
            DataPersistenceManager.Instance.UnregisterDataPersistence(this);
    }

    public void LoadData(GameData data)
    {
        currentScore = data.totalScore;
        GameEvents.ScoreChanged(currentScore);
    }

    public void SaveData(ref GameData data)
    {
        data.totalScore = currentScore;
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        GameEvents.ScoreChanged(currentScore);
    }

    public int GetScore() => currentScore;
}