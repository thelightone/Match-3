using UnityEngine;

/// <summary>
/// Data-driven конфигурация доски. Создаётся через Create → Match3 → Board Config.
/// </summary>
[CreateAssetMenu(fileName = "BoardConfig", menuName = "Match3/Board Config")]
public class BoardConfig : ScriptableObject
{
    [SerializeField] [Min(1)] private int _width = 6;
    [SerializeField] [Min(1)] private int _height = 6;
    [SerializeField] [Min(0f)] private float _fallDuration = 0.5f;
    [SerializeField] [Min(0f)] private float _pauseBeforeFall = 1f;
    [SerializeField] [Min(0)] private int _spawnRowsAbove = 2;
    [SerializeField] [Min(0f)] private float _delayBeforeNewFruitsFall = 1f;
    [SerializeField] [Min(1)] private int _poolInitialCountPerType = 3;

    public int Width => _width;
    public int Height => _height;
    public float FallDuration => _fallDuration;
    public float PauseBeforeFall => _pauseBeforeFall;
    public int SpawnRowsAbove => _spawnRowsAbove;
    public float DelayBeforeNewFruitsFall => _delayBeforeNewFruitsFall;
    public int PoolInitialCountPerType => _poolInitialCountPerType;

    public float SpacingX => (float)(_width - 1) / 2f;
    public float SpacingY => (float)(_height - 1) / 2f;

    /// <summary>Создаёт runtime-конфиг с заданными параметрами (fallback при отсутствии asset).</summary>
    public static BoardConfig CreateRuntime(int width, int height, float fallDuration = 0.5f,
        float pauseBeforeFall = 1f, int spawnRowsAbove = 2, float delayBeforeNewFruitsFall = 1f,
        int poolInitialCountPerType = 3)
    {
        var c = CreateInstance<BoardConfig>();
        c._width = Mathf.Max(1, width);
        c._height = Mathf.Max(1, height);
        c._fallDuration = fallDuration;
        c._pauseBeforeFall = pauseBeforeFall;
        c._spawnRowsAbove = spawnRowsAbove;
        c._delayBeforeNewFruitsFall = delayBeforeNewFruitsFall;
        c._poolInitialCountPerType = poolInitialCountPerType;
        return c;
    }
}
