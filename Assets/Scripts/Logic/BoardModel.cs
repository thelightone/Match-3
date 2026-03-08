using System;
using System.Collections.Generic;
using UnityEngine;
using static Fruit;

/// <summary>
/// Чистая игровая логика доски: состояние сетки, поиск серий, свап, гравитация, спавн.
/// Без зависимостей от Unity и представления.
/// </summary>
public class BoardModel
{
    private readonly int _width;
    private readonly int _height;
    private readonly int _minMatchCount;
    private FruitType?[,] _grid;

    public int Width => _width;
    public int Height => _height;

    public BoardModel(int width, int height, int minMatchCount = 3)
    {
        _width = width;
        _height = height;
        _minMatchCount = minMatchCount;
        _grid = new FruitType?[_width, _height];
    }

    public FruitType? GetCell(int x, int y)
    {
        if (!IsInBounds(x, y)) return null;
        return _grid[x, y];
    }

    public void SetCell(int x, int y, FruitType? type)
    {
        if (IsInBounds(x, y))
            _grid[x, y] = type;
    }

    public bool IsInBounds(int x, int y) =>
        x >= 0 && x < _width && y >= 0 && y < _height;

    /// <summary>
    /// Заполняет доску случайными типами и убирает начальные серии (повторяет, пока есть совпадения).
    /// </summary>
    public void Initialize(Func<FruitType> getRandomType)
    {
        for (int y = 0; y < _height; y++)
            for (int x = 0; x < _width; x++)
                _grid[x, y] = getRandomType();

        List<Vector2Int> matched;
        while ((matched = GetMatchedCells()).Count > 0)
        {
            foreach (var c in matched)
                _grid[c.x, c.y] = getRandomType();
        }
    }

    /// <summary>
    /// Возвращает все ячейки, входящие в серии из 3+.
    /// </summary>
    public List<Vector2Int> GetMatchedCells()
    {
        var marked = new HashSet<Vector2Int>();
        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                var type = _grid[x, y];
                if (type == null) continue;
                var result = GetConnectedMatch(x, y, type.Value);
                if (result != null && result.Count >= _minMatchCount)
                {
                    foreach (var c in result)
                        marked.Add(c);
                }
            }
        }
        return new List<Vector2Int>(marked);
    }

    private List<Vector2Int> GetConnectedMatch(int startX, int startY, FruitType type)
    {
        var horizontal = new List<Vector2Int> { new Vector2Int(startX, startY) };
        CheckDirection(startX, startY, type, 1, 0, horizontal);
        CheckDirection(startX, startY, type, -1, 0, horizontal);

        if (horizontal.Count >= _minMatchCount)
        {
            var super = TrySuperMatch(horizontal, true);
            return super ?? horizontal;
        }

        var vertical = new List<Vector2Int> { new Vector2Int(startX, startY) };
        CheckDirection(startX, startY, type, 0, 1, vertical);
        CheckDirection(startX, startY, type, 0, -1, vertical);

        if (vertical.Count >= _minMatchCount)
        {
            var super = TrySuperMatch(vertical, false);
            return super ?? vertical;
        }

        return horizontal.Count >= _minMatchCount ? horizontal : vertical.Count >= _minMatchCount ? vertical : null;
    }

    private void CheckDirection(int startX, int startY, FruitType type, int dx, int dy, List<Vector2Int> result)
    {
        int x = startX + dx, y = startY + dy;
        while (IsInBounds(x, y) && _grid[x, y] == type)
        {
            result.Add(new Vector2Int(x, y));
            x += dx;
            y += dy;
        }
    }

    private List<Vector2Int> TrySuperMatch(List<Vector2Int> line, bool wasHorizontal)
    {
        int perpDx = wasHorizontal ? 0 : 1;
        int perpDy = wasHorizontal ? 1 : 0;
        foreach (var c in line)
        {
            var extra = new List<Vector2Int>();
            CheckDirection(c.x, c.y, _grid[c.x, c.y].Value, perpDx, perpDy, extra);
            CheckDirection(c.x, c.y, _grid[c.x, c.y].Value, -perpDx, -perpDy, extra);
            if (extra.Count >= 2)
            {
                var combined = new List<Vector2Int>(line);
                foreach (var e in extra)
                    if (!combined.Contains(e)) combined.Add(e);
                return combined;
            }
        }
        return null;
    }

    /// <summary>
    /// Меняет местами две ячейки. Возвращает true, если ячейки соседние и свап выполнен.
    /// </summary>
    public bool TrySwap(int x1, int y1, int x2, int y2)
    {
        if (!IsInBounds(x1, y1) || !IsInBounds(x2, y2))
            return false;
        if (Mathf.Abs(x1 - x2) + Mathf.Abs(y1 - y2) != 1)
            return false;

        var t = _grid[x1, y1];
        _grid[x1, y1] = _grid[x2, y2];
        _grid[x2, y2] = t;
        return true;
    }

    /// <summary>
    /// Очищает указанные ячейки.
    /// </summary>
    public void RemoveCells(IReadOnlyList<Vector2Int> cells)
    {
        if (cells == null) return;
        foreach (var c in cells)
            if (IsInBounds(c.x, c.y))
                _grid[c.x, c.y] = null;
    }

    /// <summary>
    /// Применяет гравитацию: фрукты падают вниз. Возвращает пары (откуда, куда).
    /// </summary>
    public List<(Vector2Int from, Vector2Int to)> ApplyGravity()
    {
        var moves = new List<(Vector2Int from, Vector2Int to)>();
        for (int x = 0; x < _width; x++)
        {
            int writeY = 0;
            for (int y = 0; y < _height; y++)
            {
                if (_grid[x, y].HasValue)
                {
                    if (writeY != y)
                    {
                        _grid[x, writeY] = _grid[x, y];
                        _grid[x, y] = null;
                        moves.Add((new Vector2Int(x, y), new Vector2Int(x, writeY)));
                    }
                    writeY++;
                }
            }
        }
        return moves;
    }

    /// <summary>
    /// Заполняет пустые верхние ячейки новыми типами. Возвращает список (позиция, тип).
    /// </summary>
    public List<(Vector2Int pos, FruitType type)> SpawnNewFruits(Func<FruitType> getRandomType)
    {
        var result = new List<(Vector2Int pos, FruitType type)>();
        for (int x = 0; x < _width; x++)
        {
            for (int y = _height - 1; y >= 0; y--)
            {
                if (_grid[x, y].HasValue) break;
                var type = getRandomType();
                _grid[x, y] = type;
                result.Add((new Vector2Int(x, y), type));
            }
        }
        return result;
    }

    /// <summary>
    /// Есть ли в колонке хотя бы одна пустая ячейка.
    /// </summary>
    public bool ColumnHasEmpty(int x)
    {
        for (int y = 0; y < _height; y++)
            if (!_grid[x, y].HasValue) return true;
        return false;
    }
}
