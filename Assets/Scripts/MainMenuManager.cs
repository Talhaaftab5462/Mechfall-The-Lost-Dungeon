using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class MainMenuManager : MonoBehaviour
{
    private GameObject controls, menuButtons;
    private Button helpButton, backButton;
    private static readonly Color Gold = new Color(1f, 0.827451f, 0.13725491f);
    private void Start()
    {
        Time.timeScale = 1f;
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null) return;
        Button start = null;
        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            if (button.name == "Button_Start")
            {
                start = button;
                button.onClick = new Button.ButtonClickedEvent();
                button.onClick.AddListener(Button_Start);
            }
            else if (button.name == "Button_Quit")
            {
                button.onClick = new Button.ButtonClickedEvent();
                button.onClick.AddListener(Button_Quit);
            }
        }
        if (start == null) return;
        Sprite help = LoadArt("HowToPlay"), back = LoadArt("Back");
        if (help == null || back == null)
        {
            Debug.LogWarning("How to Play artwork missing. Copy Assets/Resources/DungeonHelp from the patch.");
            return;
        }
        RectTransform row = start.transform.parent as RectTransform;
        if (row == null) return;
        menuButtons = row.gameObject;
        Vector2 original = ((RectTransform)start.transform).sizeDelta;
        float helpWidth = original.y * help.rect.width / help.rect.height;
        helpButton = CloneButton(start, row, help, "Button_HowToPlay", ShowControls);
        ((RectTransform)helpButton.transform).sizeDelta = new Vector2(helpWidth, original.y);
        helpButton.transform.SetAsFirstSibling();
        row.sizeDelta = new Vector2(row.sizeDelta.x + helpWidth, row.sizeDelta.y);
        LayoutRebuilder.ForceRebuildLayoutImmediate(row);

        controls = new GameObject("How To Play", typeof(RectTransform), typeof(Image));
        controls.transform.SetParent(canvas.transform, false);
        RectTransform overlay = (RectTransform)controls.transform;
        overlay.anchorMin = Vector2.zero; overlay.anchorMax = Vector2.one;
        overlay.offsetMin = overlay.offsetMax = Vector2.zero;
        controls.GetComponent<Image>().color = new Color(0.025f, 0.055f, 0.075f, 0.94f);
        controls.GetComponent<Image>().raycastTarget = true;
        controls.transform.SetAsLastSibling();

        Label(overlay, "HOW TO PLAY", 30, 0, 125, 400, 40, Gold, TextAlignmentOptions.Center, true);
        GameObject rule = new GameObject("Gold Divider", typeof(RectTransform), typeof(Image));
        rule.transform.SetParent(overlay, false);
        Place((RectTransform)rule.transform, 0, 97, 330, 2);
        rule.GetComponent<Image>().color = Gold; rule.GetComponent<Image>().raycastTarget = false;
        string[] keys = { "W A S D", "LEFT SHIFT", "LEFT CLICK", "SPACE", "ESC", "WALK OVER" };
        string[] actions = { "Move", "Run", "Attack", "Dash", "Pause / resume", "Collect coins & health" };
        for (int i = 0; i < keys.Length; i++)
        {
            float y = 74 - 25 * i;
            Label(overlay, keys[i], 15, -94, y, 144, 23, Gold, TextAlignmentOptions.MidlineLeft, true);
            Label(overlay, actions[i], 15, 87, y, 190, 23, new Color(1f, 0.94f, 0.76f), TextAlignmentOptions.MidlineLeft, false);
        }
        Label(overlay, "Defeat enemies, unlock gates and clear both levels.", 14, 0, -79, 420, 26, Gold, TextAlignmentOptions.Center, false);
        backButton = CloneButton(start, overlay, back, "Button_Back", HideControls);
        Place((RectTransform)backButton.transform, 0, -119, 100, 35.44f);
        controls.SetActive(false);
    }
    private Sprite LoadArt(string name)
    {
        Texture2D texture = Resources.Load<Texture2D>("DungeonHelp/" + name);
        return texture == null ? null : Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f));
    }
    private Button CloneButton(Button template, Transform parent, Sprite art, string name, UnityAction action)
    {
        Button button = Instantiate(template, parent, false);
        button.name = name;
        button.image.sprite = art;
        button.image.type = Image.Type.Simple;
        button.image.preserveAspect = true;
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(action);
        return button;
    }
    private void ShowControls()
    {
        menuButtons.SetActive(false);
        controls.SetActive(true);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
    private void HideControls()
    {
        controls.SetActive(false);
        menuButtons.SetActive(true);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
    private void Update()
    {
        if (controls != null && controls.activeSelf && Input.GetKeyDown(KeyCode.Escape)) HideControls();
    }
    private static void Place(RectTransform rect, float x, float y, float w, float h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, y); rect.sizeDelta = new Vector2(w, h);
    }
    private static void Label(Transform parent, string value, float size, float x, float y, float w, float h, Color color, TextAlignmentOptions align, bool bold)
    {
        GameObject go = new GameObject(value, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        Place(text.rectTransform, x, y, w, h);
        text.text = value; text.fontSize = size; text.color = color;
        text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        text.alignment = align; text.raycastTarget = false;
        text.enableAutoSizing = true; text.fontSizeMin = size * .75f; text.fontSizeMax = size;
    }
    public void Button_Start() { GameSession.StartNewRun(); }
    public void Button_Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
