using UnityEngine;

/// <summary>
/// Data-driven правила игры: таймер, минимальный размер серии и т.д.
/// </summary>
[CreateAssetMenu(fileName = "GameRulesConfig", menuName = "Match3/Game Rules Config")]
public class GameRulesConfig : ScriptableObject
{
    [SerializeField] [Min(1f)] private float _initialTimeSeconds = 30f;
    [SerializeField] [Min(3)] private int _minMatchCount = 3;

    public float InitialTimeSeconds => _initialTimeSeconds;
    public int MinMatchCount => _minMatchCount;
}
