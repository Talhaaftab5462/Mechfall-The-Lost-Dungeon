using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameUI_Manager gameUI_Manager;
    public Character playerCharacter;
    public bool LevelExitUnlocked { get; private set; }
    public bool Ending { get; private set; }
    public bool ChangingLevel { get; private set; }
    public int LevelNumber { get { return SceneManager.GetActiveScene().name == GameSession.SecondLevel ? 2 : 1; } }
    private Spawner[] spawners;
    public int ActiveEnemies
    {
        get
        {
            int count = 0;
            if (spawners != null)
                foreach (Spawner spawner in spawners)
                    if (spawner != null) count += spawner.AliveCount;
            return count;
        }
    }
    private void Awake()
    {
        Time.timeScale = 1f;
        playerCharacter = GameObject.FindWithTag("Player").GetComponent<Character>();
        GameSession.BeginLevel(SceneManager.GetActiveScene().name);
        playerCharacter.Coin = GameSession.Coins;
    }
    private void Start()
    {
        spawners = FindObjectsByType<Spawner>(FindObjectsSortMode.None);
    }
    private void Update()
    {
        if (Ending || ChangingLevel) return;
        GameSession.UpdateCoins(playerCharacter.Coin);
        if (playerCharacter.CurrentState == Character.CharacterState.Dead)
        {
            EndRun(false);
            return;
        }
        if (Time.timeScale > 0) GameSession.Tick(Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Escape)) gameUI_Manager.TogglePauseUI();
    }
    public void GameFinished()
    {
        if (Ending || ChangingLevel) return;
        EndRun(playerCharacter.CurrentState != Character.CharacterState.Dead);
    }
    public void GameLevelUp()
    {
        if (Ending || ChangingLevel) return;
        LevelExitUnlocked = true;
        gameUI_Manager.show_GameLevelUp();
    }
    private void EndRun(bool won)
    {
        Ending = true;
        Time.timeScale = 1f;
        if (won) playerCharacter.IsInvincible = true;
        PlayerInput input = playerCharacter.GetComponent<PlayerInput>();
        if (input != null) { input.clearCache(); input.enabled = false; }
        StartCoroutine(ShowResult(won));
    }
    private IEnumerator ShowResult(bool won)
    {
        // Let the original death / victory feedback finish before changing scene.
        yield return new WaitForSecondsRealtime(won ? 1.5f : 2.5f);
        GameSession.UpdateCoins(playerCharacter.Coin);
        GameSession.Finish(won);
    }
    public bool TryBeginLevelTransition()
    {
        if (LevelNumber != 1 || !LevelExitUnlocked || Ending || ChangingLevel || Time.timeScale == 0 ||
            playerCharacter.CurrentState == Character.CharacterState.Dead) return false;
        ChangingLevel = true;
        playerCharacter.IsInvincible = true;
        PlayerInput input = playerCharacter.GetComponent<PlayerInput>();
        if (input != null) { input.clearCache(); input.enabled = false; }
        return true;
    }
    public void LoadNextLevel()
    {
        if (!ChangingLevel || Ending) return;
        GameSession.UpdateCoins(playerCharacter.Coin);
        GameSession.SaveCheckpoint();
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameSession.SecondLevel);
    }
    public void return_MainMenu() { GameSession.Menu(); }
    public void Restart() { GameSession.Retry(); }
}
