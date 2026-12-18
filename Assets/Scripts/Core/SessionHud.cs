using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SessionHud : MonoBehaviour
{
    static readonly Color Gold = new Color(0.86f, 0.76f, 0.55f, 1f);
    static readonly Color Ink = new Color(0.1f, 0.07f, 0.15f, 0.94f);
    static readonly Color ButtonInk = new Color(0.24f, 0.17f, 0.34f, 1f);

    const string AllowanceKey = "Hud_AllowancesLeft";
    const int DefaultAllowances = 3;

    GameObject pauseRoot;
    Slider volumeSlider;
    Toggle fullscreenToggle;
    TMP_Text volumeLabel;
    TMP_Text allowanceLabel;
    TMP_Text interactLabel;
    TMP_Text progressLabel;
    Button allowanceButton;

    public static void Ensure()
    {
        if (FindFirstObjectByType<SessionHud>() != null) return;

        GameObject go = new GameObject("SessionHud");
        go.AddComponent<SessionHud>();
    }

    void Awake()
    {
        Build();
        float volume = GameSaveManager.LoadVolume();
        bool fullscreen = GameSaveManager.LoadFullscreen();
        volumeSlider.SetValueWithoutNotify(volume);
        fullscreenToggle.SetIsOnWithoutNotify(fullscreen);
        volumeLabel.text = Percent(volume);
        pauseRoot.SetActive(false);
    }

    void Start()
    {
        RunProgress.GrantPendingClearRewards();
    }

    void Update()
    {
        if (GameplayInput.PausePressed())
            SetPaused(!GameplayLocks.IsPaused);

        bool showInteract = InteractPrompt.Visible && !GameplayLocks.Blocked;
        interactLabel.gameObject.SetActive(showInteract);

        int cleared = RunProgress.CompletedCount;
        progressLabel.text = $"Cleared {cleared}/5    Stakes x{RunProgress.BetScale:0.00}";
        RefreshAllowance();
    }

    void SetPaused(bool paused)
    {
        GameplayLocks.SetPaused(paused);
        pauseRoot.SetActive(paused);
        if (!paused) return;

        float volume = GameSaveManager.LoadVolume();
        bool fullscreen = GameSaveManager.LoadFullscreen();
        volumeSlider.SetValueWithoutNotify(volume);
        fullscreenToggle.SetIsOnWithoutNotify(fullscreen);
        volumeLabel.text = Percent(volume);
        RefreshAllowance();
    }

    void OnVolumeChanged(float value)
    {
        volumeLabel.text = Percent(value);
        GameSaveManager.SaveSettingsStatic(value, fullscreenToggle != null && fullscreenToggle.isOn);
    }

    void OnFullscreenChanged(bool value)
    {
        float volume = volumeSlider != null ? volumeSlider.value : GameSaveManager.LoadVolume();
        GameSaveManager.SaveSettingsStatic(volume, value);
    }

    static int GetAllowancesLeft()
    {
        if (!PlayerPrefs.HasKey(AllowanceKey))
            return DefaultAllowances;
        return Mathf.Max(0, PlayerPrefs.GetInt(AllowanceKey, DefaultAllowances));
    }

    void RefreshAllowance()
    {
        if (allowanceButton == null || allowanceLabel == null) return;

        WalletManager wallet = WalletManager.Instance;
        int left = wallet != null ? GetAllowancesLeft() : 0;
        int minimumBet = GamblingRound.ScaledBet(25);
        bool broke = wallet != null && wallet.Balance < minimumBet;
        int allowance = wallet != null ? Mathf.Max(40, minimumBet - wallet.Balance) : 40;
        allowanceButton.interactable = wallet != null && left > 0 && broke;
        allowanceLabel.text = left <= 0
            ? "Allowance used up"
            : broke
                ? $"Claim ${allowance} allowance ({left} left)"
                : $"Allowance ready if you go broke ({left} left)";
    }

    void ClaimAllowance()
    {
        WalletManager wallet = WalletManager.Instance;
        int left = GetAllowancesLeft();
        int minimumBet = GamblingRound.ScaledBet(25);
        if (wallet == null || left <= 0 || wallet.Balance >= minimumBet) return;

        wallet.AddFunds(Mathf.Max(40, minimumBet - wallet.Balance));
        PlayerPrefs.SetInt(AllowanceKey, left - 1);
        PlayerPrefs.Save();

        RefreshAllowance();
        SaveAndKeepPlaying();
    }

    void Resume() => SetPaused(false);

    void GoToMenu()
    {
        SaveAndKeepPlaying();
        GameplayLocks.SetPaused(false);
        SceneManager.LoadScene("mainmenu");
    }

    void Quit()
    {
        SaveAndKeepPlaying();
        GameplayLocks.SetPaused(false);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    static void SaveAndKeepPlaying()
    {
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        GameSaveManager.SaveSession(player != null ? player.transform : null);
    }

    static string Percent(float value) => Mathf.RoundToInt(value * 100f) + "%";

    void Build()
    {
        GameObject canvasGo = new GameObject("SessionCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 400;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();
        canvasRect.anchorMin = Vector2.zero;
        canvasRect.anchorMax = Vector2.one;
        canvasRect.offsetMin = Vector2.zero;
        canvasRect.offsetMax = Vector2.zero;

        progressLabel = CreateText("Progress", canvasRect, Gold, 28, TextAlignmentOptions.Center);
        SetAnchors(progressLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -28f), new Vector2(900f, 40f));

        interactLabel = CreateText("Interact", canvasRect, Gold, 32, TextAlignmentOptions.Center);
        interactLabel.text = "E  /  X   to play";
        SetAnchors(interactLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 78f), new Vector2(700f, 48f));
        interactLabel.gameObject.SetActive(false);

        TMP_Text controls = CreateText("Controls", canvasRect, new Color(Gold.r, Gold.g, Gold.b, 0.85f), 22, TextAlignmentOptions.Center);
        controls.text = "Move A/D or stick    Jump Space/A    Shop B/Y    Pause Esc/Start";
        SetAnchors(controls.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(1200f, 36f));

        pauseRoot = CreateRectImage("Pause", canvasRect, Ink, out _).gameObject;
        RectTransform pauseRect = pauseRoot.GetComponent<RectTransform>();
        SetAnchors(pauseRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        TMP_Text title = CreateText("Title", pauseRect, Gold, 54, TextAlignmentOptions.Center);
        title.text = "Paused";
        SetAnchors(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(600f, 70f));

        volumeLabel = CreateText("VolumeLabel", pauseRect, Gold, 28, TextAlignmentOptions.MidlineLeft);
        volumeLabel.text = "Volume 80%";
        SetAnchors(volumeLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), new Vector2(-220f, 160f), new Vector2(440f, 40f));

        volumeSlider = BuildSlider(pauseRect, new Vector2(0f, 100f), new Vector2(440f, 28f));
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        fullscreenToggle = BuildToggle(pauseRect, "Fullscreen", new Vector2(0f, 30f));
        fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);

        CreateButton(pauseRect, "Resume", new Vector2(0f, -50f), Resume);
        CreateButton(pauseRect, "Main menu", new Vector2(0f, -130f), GoToMenu);
        CreateButton(pauseRect, "Quit", new Vector2(0f, -210f), Quit);

        allowanceButton = CreateButton(pauseRect, "Allowance", new Vector2(0f, -300f), ClaimAllowance);
        allowanceLabel = allowanceButton.GetComponentInChildren<TMP_Text>();
    }

    static Slider BuildSlider(RectTransform parent, Vector2 position, Vector2 size)
    {
        RectTransform root = CreateRect("VolumeSlider", parent, position, size);
        Image background = CreateRectImage("Background", root, new Color(0.16f, 0.12f, 0.22f, 1f), out _);
        Stretch(background.rectTransform);

        RectTransform fill = CreateRect("Fill", root, Vector2.zero, size);
        Stretch(fill);
        Image fillImage = CreateRectImage("FillImage", fill, new Color(0.75f, 0.62f, 0.38f, 1f), out _);
        fillImage.rectTransform.anchorMin = Vector2.zero;
        fillImage.rectTransform.anchorMax = Vector2.one;
        fillImage.rectTransform.offsetMin = new Vector2(4f, 4f);
        fillImage.rectTransform.offsetMax = new Vector2(-4f, -4f);

        Slider slider = root.gameObject.AddComponent<Slider>();
        slider.fillRect = fillImage.rectTransform;
        slider.targetGraphic = background;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.8f;
        return slider;
    }

    static Toggle BuildToggle(RectTransform parent, string caption, Vector2 position)
    {
        RectTransform root = CreateRect("Fullscreen", parent, position, new Vector2(440f, 48f));
        Image box = CreateRectImage("Box", root, new Color(0.16f, 0.12f, 0.22f, 1f), out _);
        SetAnchors(box.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(22f, 0f), new Vector2(32f, 32f));

        Image check = CreateRectImage("Check", box.rectTransform, Gold, out _);
        Stretch(check.rectTransform);
        check.rectTransform.offsetMin = new Vector2(6f, 6f);
        check.rectTransform.offsetMax = new Vector2(-6f, -6f);

        TMP_Text label = CreateText("Label", root, Gold, 28, TextAlignmentOptions.MidlineLeft);
        label.text = caption;
        SetAnchors(label.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, 0.5f), new Vector2(150f, 0f), new Vector2(280f, 40f));

        Toggle toggle = root.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = box;
        toggle.graphic = check;
        toggle.isOn = true;
        return toggle;
    }

    static Button CreateButton(RectTransform parent, string caption, Vector2 position, UnityEngine.Events.UnityAction onClick)
    {
        Image image = CreateButtonImage(caption, parent, ButtonInk, out Button button);
        SetAnchors(image.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(440f, 64f));
        button.onClick.AddListener(onClick);

        TMP_Text label = CreateText("Label", image.rectTransform, Gold, 28, TextAlignmentOptions.Center);
        label.text = caption;
        Stretch(label.rectTransform);
        return button;
    }

    static Image CreateButtonImage(string name, Transform parent, Color color, out Button button)
    {
        Image image = CreateRectImage(name, parent, color, out _);
        button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        return image;
    }

    static Image CreateRectImage(string name, Transform parent, Color color, out RectTransform rect)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        rect = go.GetComponent<RectTransform>();
        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        return image;
    }

    static TMP_Text CreateText(string name, Transform parent, Color color, float size, TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.font = Font();
        text.color = color;
        text.fontSize = size;
        text.alignment = alignment;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        return text;
    }

    static RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        SetAnchors(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, size);
        return rect;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    static void SetAnchors(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    static TMP_FontAsset Font()
    {
        if (TMP_Settings.defaultFontAsset != null) return TMP_Settings.defaultFontAsset;
        return Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
    }
}
