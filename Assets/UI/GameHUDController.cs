using UnityEngine;
using UnityEngine.UIElements;

public class GameHUDController : MonoBehaviour
{
    [SerializeField] private GameController _gameController;

    private UIDocument _document;

    private VisualElement _loseMenuVisualTree;
    private VisualElement _winMenuVisualTree;
    private VisualElement _playerHUDVisualTree;

    private VisualElement _expBarFill;
    private VisualElement _healthBarFill;

    private Button _loseRetryButton;
    private Button _winRetryButton;

    private Label _scoreLabel;
    private Label _zombieCountLabel;
    private Label _elapsedTimeLabel;
    private Label _lvlLabel;

    private int _score;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();

        if (_document == null)
        {
            Debug.LogError("GameHUDController: UIDocument is missing!");
            return;
        }

        VisualElement root = _document.rootVisualElement;

        // Get main UI elements
        _loseMenuVisualTree = root.Q("LoseMenuVisualTree");
        _winMenuVisualTree = root.Q("WinMenuVisualTree");
        _playerHUDVisualTree = root.Q("PlayerHUDVisualTree");

        // Check parent elements
        if (_loseMenuVisualTree == null)
            Debug.LogError("Missing LoseMenuVisualTree in UXML!");

        if (_winMenuVisualTree == null)
            Debug.LogError("Missing WinMenuVisualTree in UXML!");

        if (_playerHUDVisualTree == null)
        {
            Debug.LogError("Missing PlayerHUDVisualTree in UXML!");
            return;
        }

        // Get HUD elements
        _expBarFill = _playerHUDVisualTree.Q("ExpBarFill");
        _healthBarFill = _playerHUDVisualTree.Q("HealthBarFill");

        _elapsedTimeLabel =
            _playerHUDVisualTree.Q<Label>("ElapsedTimeLabel");

        _lvlLabel =
            _playerHUDVisualTree.Q<Label>("LvlLabel");

        _scoreLabel =
            _playerHUDVisualTree.Q<Label>("ScoreLabel");

        _zombieCountLabel =
            _playerHUDVisualTree.Q<Label>("ZombieCountLabel");

        // Get menu buttons only if their parent exists
        //if (_loseMenuVisualTree != null)
        //    _loseRetryButton =
         //       _loseMenuVisualTree.Q<Button>("RetryButton");

        //if (_winMenuVisualTree != null)
         //   _winRetryButton =
          //      _winMenuVisualTree.Q<Button>("RetryButton");

        // Check important HUD elements
        if (_scoreLabel == null)
            Debug.LogWarning("ScoreLabel was not found!");

        if (_zombieCountLabel == null)
            Debug.LogWarning("ZombieCountLabel was not found!");
    }

    private void Start()
    {
        DisableAllDisplay();

        _playerHUDVisualTree.style.display = DisplayStyle.Flex;

        UpdateScoreLabel();
        UpdateZombieCount(0, 20);
    }

    private void OnEnable()
    {
        if (_loseRetryButton != null)
            _loseRetryButton.RegisterCallback<ClickEvent>(
                OnLoseRetryButtonClicked);

        if (_winRetryButton != null)
            _winRetryButton.RegisterCallback<ClickEvent>(
                OnWinRetryButtonClicked);
    }

    private void OnDisable()
    {
        if (_loseRetryButton != null)
            _loseRetryButton.UnregisterCallback<ClickEvent>(
                OnLoseRetryButtonClicked);

        if (_winRetryButton != null)
            _winRetryButton.UnregisterCallback<ClickEvent>(
                OnWinRetryButtonClicked);
    }

    private void Update()
    {
        UpdateLevelLabel();
    }

    private void DisableAllDisplay()
    {
        _loseMenuVisualTree.style.display = DisplayStyle.None;
        _winMenuVisualTree.style.display = DisplayStyle.None;
    }

    // SCORE
    public void AddPoints(int points)
    {
        _score += points;
        UpdateScoreLabel();
    }

    private void UpdateScoreLabel()
    {
        if (_scoreLabel != null)
        {
            _scoreLabel.text = "SCORE: " + _score;
        }
    }

    // ZOMBIE COUNTER
    public void UpdateZombieCount(int current, int maximum)
    {
        if (_zombieCountLabel != null)
        {
            _zombieCountLabel.text =
                "ZOMBIES: " + current + " / " + maximum;
        }
    }

    // EXPERIENCE BAR
    public void SetExpBarPercent(
        float currentLevelEXP,
        float expForLevelUp)
    {
        if (_expBarFill == null || expForLevelUp <= 0f)
            return;

        float percentage =
            (currentLevelEXP / expForLevelUp) * 100f;

        percentage = Mathf.Clamp(percentage, 0f, 100f);

        _expBarFill.style.width = Length.Percent(percentage);
    }

    // HEALTH BAR
    public void SetHealthBarPercent(
        float currentHealth,
        float maxHealth)
    {
        if (_healthBarFill == null || maxHealth <= 0f)
            return;

        float percentage =
            (currentHealth / maxHealth) * 100f;

        percentage = Mathf.Clamp(percentage, 0f, 100f);

        _healthBarFill.style.width = Length.Percent(percentage);
    }

    private void UpdateLevelLabel()
    {
        // Connect player level system here later.
    }

    // LOSE MENU
    public void DisplayLoseMenu()
    {
        _loseMenuVisualTree.style.display = DisplayStyle.Flex;
        _playerHUDVisualTree.style.display = DisplayStyle.None;
    }

    // WIN MENU
    public void DisplayWinMenu()
    {
        _winMenuVisualTree.style.display = DisplayStyle.Flex;
        _playerHUDVisualTree.style.display = DisplayStyle.None;
    }

    private void OnLoseRetryButtonClicked(ClickEvent evt)
    {
        Debug.Log("Retry");

        _loseMenuVisualTree.style.display = DisplayStyle.None;

        // _gameController.ReloadLevel();
    }

    private void OnWinRetryButtonClicked(ClickEvent evt)
    {
        Debug.Log("Play Again");

        _winMenuVisualTree.style.display = DisplayStyle.None;

        // _gameController.ReloadLevel();
    }
}
