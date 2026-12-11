using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameUI_Manager : MonoBehaviour
{
    public GameManager GM;
    public TextMeshProUGUI CoinText;
    public Slider HealthSlider;
    public GameObject UI_Pause;
    public GameObject UI_GameOver;
    public GameObject UI_GameFinished;
    public enum GameUI_State { GamePlay, Pause, GameOver, GameFinished, GameLevelUp }
    public GameUI_State currentState;
    private TextMeshProUGUI progressText;
    private void Start()
    {
        SwitchUIState(GameUI_State.GamePlay);
        CreateProgressHUD();
    }
    private void CreateProgressHUD()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null || CoinText == null) return;
        // Reuse the existing coin counter's font, material, weight and gold color.
        // No additional background panel: keep the original HUD visually clean.
        progressText = Instantiate(CoinText, canvas.transform, false);
        progressText.name = "Dungeon Progress";
        RectTransform rect = progressText.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -12f);
        rect.sizeDelta = new Vector2(300f, 42f);
        progressText.alignment = TextAlignmentOptions.Center;
        progressText.fontStyle = FontStyles.Bold;
        progressText.fontSize = 13f;
        progressText.enableAutoSizing = true;
        progressText.fontSizeMin = 9f;
        progressText.fontSizeMax = 13f;
        progressText.margin = Vector4.zero;
        progressText.raycastTarget = false;
        // Place below the existing pause and result overlays in the canvas.
        progressText.transform.SetAsFirstSibling();
    }
    private void Update()
    {
        if (GM == null || GM.playerCharacter == null) return;
        HealthSlider.value = GM.playerCharacter.GetComponent<Health>().CurrentHealthPrecentage;
        CoinText.text = GM.playerCharacter.Coin.ToString();
        if (progressText == null) return;
        string objective = GM.Ending ? "RUN COMPLETE" : GM.ChangingLevel ? "NEXT LEVEL" :
            GM.LevelExitUnlocked ? "ENTER THE PORTAL" : "CLEAR THE DUNGEON";
        progressText.text = $"LEVEL {GM.LevelNumber}/2   |   {GameSession.FormatTime(GameSession.Elapsed)}   |   KILLS {GameSession.EnemiesDefeated}\n" +
            $"<size=85%>{objective}{(GM.ActiveEnemies > 0 && !GM.LevelExitUnlocked && !GM.Ending && !GM.ChangingLevel ? $"  /  {GM.ActiveEnemies} LEFT" : "")}</size>";
        progressText.gameObject.SetActive(currentState != GameUI_State.Pause);
    }
    private void SwitchUIState(GameUI_State state)
    {
        UI_GameFinished.SetActive(false);
        UI_GameOver.SetActive(false);
        UI_Pause.SetActive(state == GameUI_State.Pause);
        Time.timeScale = state == GameUI_State.Pause ? 0f : 1f;
        currentState = state;
    }
    public void TogglePauseUI()
    {
        if (GM.Ending || GM.ChangingLevel) return;
        if (currentState == GameUI_State.GamePlay || currentState == GameUI_State.GameLevelUp)
            SwitchUIState(GameUI_State.Pause);
        else if (currentState == GameUI_State.Pause)
            SwitchUIState(GM.LevelExitUnlocked ? GameUI_State.GameLevelUp : GameUI_State.GamePlay);
    }
    public void Button_MainMenu() { GM.return_MainMenu(); }
    public void Button_Restart() { GM.Restart(); }
    public void show_GameOver() { SwitchUIState(GameUI_State.GameOver); }
    public void show_GameFinished() { SwitchUIState(GameUI_State.GameFinished); }
    public void show_GameLevelUp() { SwitchUIState(GameUI_State.GameLevelUp); }
}
