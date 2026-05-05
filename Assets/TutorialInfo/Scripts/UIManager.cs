using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    private VisualElement root;

    private VisualElement loginScreen;
    private VisualElement hudPanel;
    private VisualElement mainMenuPanel;
    private VisualElement gameOverPanel;
    private VisualElement recordsPanel;

    private TextField loginField;
    private Label errorLabel;
    private Button startButton;

    private Label timerLabel;
    private Label coinsLabel;
    private Label livesLabel;
    private Label collisionsLabel;

    private Button restartButton;
    private Button recordsMenuButton;
    private Button quitButton;

    private Label gameOverTitle;
    private Label gameOverStats;
    private Button restartGameOverButton;
    private Button recordsGameOverButton;
    private Button quitGameOverButton;

    private VisualElement recordsContainer;
    private Button closeRecordsButton;

    void Awake()
    {
        var doc = GetComponent<UIDocument>();
        root = doc.rootVisualElement;

        loginScreen = root.Q("LoginScreen");
        hudPanel = root.Q("HudPanel");
        mainMenuPanel = root.Q("MainMenuPanel");
        gameOverPanel = root.Q("GameOverPanel");
        recordsPanel = root.Q("RecordsPanel");

        loginField = root.Q<TextField>("LoginField");
        errorLabel = root.Q<Label>("ErrorLabel");
        startButton = root.Q<Button>("StartButton");

        timerLabel = root.Q<Label>("TimerLabel");
        coinsLabel = root.Q<Label>("CoinsLabel");
        livesLabel = root.Q<Label>("LivesLabel");
        collisionsLabel = root.Q<Label>("CollisionsLabel");

        restartButton = root.Q<Button>("RestartButton");
        recordsMenuButton = root.Q<Button>("RecordsMenuButton");
        quitButton = root.Q<Button>("QuitButton");

        gameOverTitle = root.Q<Label>("GameOverTitle");
        gameOverStats = root.Q<Label>("GameOverStats");
        restartGameOverButton = root.Q<Button>("RestartGameOverButton");
        recordsGameOverButton = root.Q<Button>("RecordsGameOverButton");
        quitGameOverButton = root.Q<Button>("QuitGameOverButton");

        recordsContainer = root.Q("RecordsContainer");
        closeRecordsButton = root.Q<Button>("CloseRecordsButton");
    }

    void Start()
    {
        startButton.clicked += OnStartGame;

        restartButton.clicked += () => GameManager.Instance.RestartGame();
        recordsMenuButton.clicked += ShowRecords;
        quitButton.clicked += () => GameManager.Instance.QuitGame();

        restartGameOverButton.clicked += () => GameManager.Instance.RestartGame();
        recordsGameOverButton.clicked += ShowRecords;
        quitGameOverButton.clicked += () => GameManager.Instance.QuitGame();

        closeRecordsButton.clicked += CloseRecords;

        GameManager.Instance.OnGameOver += ShowGameOverScreen;
        GameManager.Instance.OnCoinCollected += UpdateHUD;
        GameManager.Instance.OnLifeLost += UpdateHUD;

        ShowOnly(loginScreen);

    }

    void Update()
    {
        if (IsVisible(hudPanel) && !GameManager.Instance.IsGameOver)
            UpdateTimerLabel();

        if (Keyboard.current.escapeKey.wasPressedThisFrame
            && !GameManager.Instance.IsGameOver
            && !IsVisible(loginScreen))
        {
            ToggleMainMenu();
        }
    }

    void SetVisible(VisualElement el, bool show)
    {
        el.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }

    bool IsVisible(VisualElement el) =>
        el.style.display == DisplayStyle.Flex;

    void ShowOnly(VisualElement active)
    {
        SetVisible(loginScreen, active == loginScreen);
        SetVisible(hudPanel, active == hudPanel);
        SetVisible(mainMenuPanel, active == mainMenuPanel);
        SetVisible(gameOverPanel, active == gameOverPanel);
    }

    void OnStartGame()
    {
        string login = loginField.value.Trim();
        if (login.Length < 2)
        {
            errorLabel.text = "Логін мінімум 2 символи!";
            return;
        }
        errorLabel.text = "";
        GameManager.Instance.CurrentLogin = login;
        GameManager.Instance.StartSession();

        ShowOnly(hudPanel);
        UpdateHUD();
    }

    void UpdateHUD()
    {
        var gm = GameManager.Instance;
        timerLabel.text = $" {gm.Timer:F1}с";
        coinsLabel.text = $" Монети: {gm.Coins}";
        livesLabel.text = $" Житті: {gm.Lives}";
        collisionsLabel.text = $" Зіткнень: {gm.Collisions}";
    }

    void UpdateTimerLabel()
    {
        timerLabel.text = $" {GameManager.Instance.Timer:F1}с";
    }

    void ToggleMainMenu()
    {
        bool open = IsVisible(mainMenuPanel);
        SetVisible(mainMenuPanel, !open);
        Time.timeScale = open ? 1f : 0f;
    }

    void ShowGameOverScreen()
    {
        Time.timeScale = 1f;
        var gm = GameManager.Instance;

        gameOverTitle.text = gm.IsWin ? "ПЕРЕМОГА!" : "ГРА ЗАКІНЧЕНА";
        gameOverStats.text =
            $"Гравець: {gm.CurrentLogin}\n" +
            $"Монети: {gm.Coins}\n" +
            $"Час: {gm.Timer:F1} с\n" +
            $"Зіткнень: {gm.Collisions}";

        ShowOnly(gameOverPanel);
        StartCoroutine(AutoShowRecords());
    }

    IEnumerator AutoShowRecords()
    {
        yield return new WaitForSeconds(1.5f);
        ShowRecords();
    }

    void ShowRecords()
    {
        SetVisible(recordsPanel, true);

        recordsContainer.Clear();

        recordsContainer.Add(MakeRow("#", "Логін", "Монети", "Час", "Зіткнень",
                                     isHeader: true, isHighlight: false));

        var records = GameManager.Instance.Records;
        for (int i = 0; i < records.Count; i++)
        {
            var r = records[i];
            bool mine = r.login == GameManager.Instance.CurrentLogin;
            recordsContainer.Add(MakeRow(
                (i + 1).ToString(),
                r.login,
                r.coins.ToString(),
                r.time.ToString("F1") + "с",
                r.collisions.ToString(),
                isHeader: false,
                isHighlight: mine));
        }
    }

    VisualElement MakeRow(string rank, string login, string coins,
                          string time, string col, bool isHeader, bool isHighlight)
    {
        var row = new VisualElement();
        row.AddToClassList("record-row");
        if (isHeader) row.AddToClassList("header");
        if (isHighlight) row.AddToClassList("highlight");

        foreach (var txt in new[] { rank, login, coins, time, col })
        {
            var cell = new Label(txt);
            cell.AddToClassList("record-cell");
            if (isHeader) cell.AddToClassList("header-cell");
            row.Add(cell);
        }
        return row;
    }

    void CloseRecords()
    {
        SetVisible(recordsPanel, false);
    }

    void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnGameOver -= ShowGameOverScreen;
        GameManager.Instance.OnCoinCollected -= UpdateHUD;
        GameManager.Instance.OnLifeLost -= UpdateHUD;
    }
}