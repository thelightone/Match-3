using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Фасад доски: ввод, подписка на события, делегирование логики и представления в BoardPresenter.
/// Разделение: логика — BoardModel, представление — BoardPresenter + Fruit.
/// </summary>
public class Board : MonoBehaviour
{
    [Header("Data-driven (предпочтительно)")]
    [SerializeField] private BoardConfig _boardConfig;
    [SerializeField] private GameRulesConfig _gameRulesConfig;
    [SerializeField] private FruitConfig _fruitConfig;
    [SerializeField] private Transform _fruitParent;
    [SerializeField] private GameObject _fruitBoardGO;

    [Header("Fallback при отсутствии BoardConfig")]
    [SerializeField] private int _width = 6;
    [SerializeField] private int _height = 6;
    [SerializeField] [Min(0.1f)] private float _fallDuration = 0.5f;
    [SerializeField] [Min(0f)] private float _pauseBeforeFall = 1f;
    [SerializeField] [Min(0)] private int _spawnRowsAbove = 2;
    [SerializeField] [Min(0f)] private float _delayBeforeNewFruitsFall = 1f;
    [SerializeField] [Min(1)] private int _poolInitialCountPerType = 3;

    public static Board instance;

    private BoardPresenter _presenter;

    private void OnEnable()
    {
        GameEvents.GameEnded += OnGameEnded;
    }

    private void OnDisable()
    {
        GameEvents.GameEnded -= OnGameEnded;
    }

    private void OnGameEnded()
    {
        _presenter?.OnGameEnded();
    }

    private void Awake()
    {
        instance = this;
        if (_fruitConfig == null || _fruitParent == null)
        {
            Debug.LogError("Board: FruitConfig или FruitParent не назначены.");
            return;
        }

        BoardConfig config = _boardConfig ?? BoardConfig.CreateRuntime(
            _width, _height, _fallDuration, _pauseBeforeFall,
            _spawnRowsAbove, _delayBeforeNewFruitsFall, _poolInitialCountPerType);

        _presenter = new BoardPresenter(
            config,
            _gameRulesConfig,
            _fruitConfig,
            _fruitParent);
    }

    private void Start()
    {
        if (_presenter == null) return;
        _presenter.ReturnAllToPool();
        _presenter.Initialize(this);
    }

    private void Update()
    {
        if (_presenter == null) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main != null ? Camera.main.ScreenPointToRay(new Vector3(mousePosition.x, mousePosition.y, 0f)) : default;
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != null && hit.collider.gameObject.TryGetComponent<Fruit>(out Fruit fruit))
                _presenter.SelectFruit(fruit, this);
        }
    }
}
