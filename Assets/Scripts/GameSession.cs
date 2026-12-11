using UnityEngine;
using UnityEngine.SceneManagement;

// Run statistics and a checkpoint at the beginning of level 2.
public static class GameSession
{
    public const string FirstLevel = "GameLevel01";
    public const string SecondLevel = "GameLevel02";
    public const string ResultScene = "GameResult";
    public static int Coins { get; private set; }
    public static int EnemiesDefeated { get; private set; }
    public static float Elapsed { get; private set; }
    public static bool Won { get; private set; }
    public static bool HasResult { get; private set; }
    public static string LastLevel { get; private set; } = FirstLevel;
    private static int checkpointCoins, checkpointEnemies;
    private static float checkpointElapsed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        Coins = EnemiesDefeated = checkpointCoins = checkpointEnemies = 0;
        Elapsed = checkpointElapsed = 0;
        HasResult = Won = false;
        LastLevel = FirstLevel;
    }
    public static void StartNewRun()
    {
        Reset();
        Load(FirstLevel);
    }
    public static void BeginLevel(string level)
    {
        LastLevel = level;
        HasResult = Won = false;
        if (level == FirstLevel)
        {
            checkpointCoins = checkpointEnemies = 0;
            checkpointElapsed = 0;
        }
        Coins = checkpointCoins;
        EnemiesDefeated = checkpointEnemies;
        Elapsed = checkpointElapsed;
    }
    public static void UpdateCoins(int coins) { Coins = coins; }
    public static void CountEnemy() { EnemiesDefeated++; }
    public static void Tick(float delta) { Elapsed += delta; }
    public static void SaveCheckpoint()
    {
        checkpointCoins = Coins;
        checkpointEnemies = EnemiesDefeated;
        checkpointElapsed = Elapsed;
    }
    public static void Finish(bool won)
    {
        Won = won;
        HasResult = true;
        Load(ResultScene);
    }
    public static void Retry() { Load(LastLevel == SecondLevel ? SecondLevel : FirstLevel); }
    public static void Menu() { Reset(); Load("MainMenu"); }
    private static void Load(string scene)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
    public static string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return $"{total / 60:00}:{total % 60:00}";
    }
}
