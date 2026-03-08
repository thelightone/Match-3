using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Централизованные игровые события (event-driven архитектура).
/// Логика поднимает события; представление и UI подписываются и реагируют.
/// </summary>
public static class GameEvents
{
    // --- Игровой цикл ---
    /// <summary>Вызывается при уничтожении фруктов. Параметр — количество.</summary>
    public static event Action<int> FruitsDestroyed;

    /// <summary>Вызывается при окончании игры (таймер 0).</summary>
    public static event Action GameEnded;

    /// <summary>Доска инициализирована (для подписчиков представления).</summary>
    public static event Action BoardInitialized;

    // --- Доска: свап и матчи ---
    /// <summary>Свап двух ячеек выполнен (логика). Параметры: (x1,y1), (x2,y2).</summary>
    public static event Action<Vector2Int, Vector2Int> SwapCompleted;

    /// <summary>Свап откатан (ход не дал матча).</summary>
    public static event Action<Vector2Int, Vector2Int> SwapReverted;

    /// <summary>Найдены ячейки для удаления (координаты). Подписчик представления проигрывает эффекты.</summary>
    public static event Action<IReadOnlyList<Vector2Int>> MatchesFound;

    // --- Raise-методы ---
    public static void RaiseFruitsDestroyed(int count) => FruitsDestroyed?.Invoke(count);
    public static void RaiseGameEnded() => GameEnded?.Invoke();
    public static void RaiseBoardInitialized() => BoardInitialized?.Invoke();
    public static void RaiseSwapCompleted(Vector2Int a, Vector2Int b) => SwapCompleted?.Invoke(a, b);
    public static void RaiseSwapReverted(Vector2Int a, Vector2Int b) => SwapReverted?.Invoke(a, b);
    public static void RaiseMatchesFound(IReadOnlyList<Vector2Int> cells) => MatchesFound?.Invoke(cells);
}
