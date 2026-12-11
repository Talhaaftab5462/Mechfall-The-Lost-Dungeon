using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

// The result scene shares the original animated menu and sprite atlas.
public class ResultScreen : MonoBehaviour
{
    public Sprite victoryArt, defeatArt, dividerArt, restartArt, menuArt;
    public TMP_FontAsset gameFont;
    private RectTransform panel;
    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        for (int i = 0; i < transform.childCount; i++) transform.GetChild(i).gameObject.SetActive(false);
        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
        }
        if (FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        Image shade = MakeImage(transform, "Backdrop", null, Vector2.zero, Vector2.zero);
        RectTransform s = shade.rectTransform;
        s.anchorMin = Vector2.zero; s.anchorMax = Vector2.one; s.offsetMin = s.offsetMax = Vector2.zero;
        // The original result UI uses a black full-screen dimmer, gold atlas
        // artwork, a gold rule and the same two yellow buttons. No extra card.
        shade.color = new Color(0f, 0f, 0f, 0.6509804f);
        panel = shade.rectTransform;
        bool hasResult = GameSession.HasResult;
        bool won = hasResult && GameSession.Won;
        if (hasResult)
            MakeImage(panel, "Result Artwork", won ? victoryArt : defeatArt,
                new Vector2(0, 88), new Vector2(300, 45));
        else
            MakeText("Preview", "RESULT", 28, new Vector2(0, 88), new Vector2(320, 40), new Color(1f, 0.7858338f, 0f));
        MakeImage(panel, "Gold Divider", dividerArt, new Vector2(0, 53), new Vector2(320, 21));
        // The only dynamic text matches the original gold coin counter.
        MakeText("Stats", $"COINS {GameSession.Coins}   |   KILLS {GameSession.EnemiesDefeated}   |   {GameSession.FormatTime(GameSession.Elapsed)}",
            18, new Vector2(0, 15), new Vector2(420, 34), new Color(1f, 0.7858338f, 0f));
        Button restart = MakeButton("Restart", restartArt, new Vector2(0, -35), () => { if (won || !hasResult) GameSession.StartNewRun(); else GameSession.Retry(); });
        MakeButton("Main Menu", menuArt, new Vector2(0, -84), GameSession.Menu);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(restart.gameObject);
    }
    private Image MakeImage(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        RectTransform rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position; rect.sizeDelta = size;
        image.sprite = sprite; image.preserveAspect = sprite != null; image.raycastTarget = false;
        return image;
    }
    private void MakeText(string name, string value, float size, Vector2 position, Vector2 bounds, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(panel, false);
        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        if (gameFont != null) text.font = gameFont;
        text.rectTransform.anchorMin = text.rectTransform.anchorMax = text.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        text.rectTransform.anchoredPosition = position; text.rectTransform.sizeDelta = bounds;
        text.text = value; text.fontSize = size; text.color = color;
        text.fontStyle = FontStyles.Bold;
        text.enableAutoSizing = true; text.fontSizeMin = 10; text.fontSizeMax = size;
        text.alignment = TextAlignmentOptions.Center; text.raycastTarget = false;
    }
    private Button MakeButton(string name, Sprite sprite, Vector2 position, UnityAction action)
    {
        Image image = MakeImage(panel, name, sprite, position, new Vector2(150, 43));
        image.raycastTarget = true;
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.84f, 0.35f);
        colors.selectedColor = Color.white;
        colors.pressedColor = new Color(0.8f, 0.62f, 0.15f);
        button.colors = colors;
        button.onClick.AddListener(action);
        return button;
    }
}
