using UnityEngine;
using TMPro;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private GameObject _gameOverPanel;

    [Header("Game Settings (Data-driven)")]
    [SerializeField] private GameRulesConfig _gameRulesConfig;
    [SerializeField] [Min(1f)] private float _initialTimeSecondsFallback = 30f;

    private float _timeRemaining;
    private int _score;
    private bool _isGameEnded;

    private void OnEnable()
    {
        GameEvents.FruitsDestroyed += OnFruitsDestroyed;
    }

    private void OnDisable()
    {
        GameEvents.FruitsDestroyed -= OnFruitsDestroyed;
    }

    private void Awake()
    {
        _timeRemaining = _gameRulesConfig != null ? _gameRulesConfig.InitialTimeSeconds : _initialTimeSecondsFallback;
        _score = 0;
        _isGameEnded = false;

        UpdateTimerDisplay();
        UpdateScoreDisplay();

        if (_gameOverPanel != null)
            _gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (_isGameEnded)
            return;

        _timeRemaining -= Time.deltaTime;

        if (_timeRemaining < 0f)
            _timeRemaining = 0f;

        UpdateTimerDisplay();

        if (_timeRemaining <= 0f)
            EndGame();
    }

    private void OnFruitsDestroyed(int count)
    {
        if (_isGameEnded)
            return;

        _score += count;
        UpdateScoreDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (_timerText != null)
            _timerText.text = Mathf.CeilToInt(_timeRemaining).ToString();
    }

    private void UpdateScoreDisplay()
    {
        if (_scoreText != null)
            _scoreText.text = _score.ToString();
    }

    private void EndGame()
    {
        _isGameEnded = true;
        Time.timeScale = 0f;

        if (_gameOverPanel != null)
            _gameOverPanel.SetActive(true);

        GameEvents.RaiseGameEnded();
    }

    /// <summary>
    /// Вызвать из кнопки "Заново" на панели Game Over.
    /// </summary>
    public void Restart()
    {
        Time.timeScale = 1f;
        UnitySceneManager.LoadScene(UnitySceneManager.GetActiveScene().buildIndex);
    }
}
