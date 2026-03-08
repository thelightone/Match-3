using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Fruit;

/// <summary>
/// Связывает логику доски (BoardModel) и представление (сетка фруктов).
/// Реагирует на ввод, вызывает модель, обновляет вид и поднимает события.
/// </summary>
public class BoardPresenter
{
    private readonly BoardConfig _boardConfig;
    private readonly GameRulesConfig _gameRulesConfig;
    private readonly BoardModel _model;
    private readonly FruitPool _pool;
    private readonly Transform _fruitParent;
    private readonly Func<FruitType> _getRandomType;

    private GameObject[,] _viewGrid;
    private Fruit _selectedFruit;
    private bool _isProcessingMove;
    private bool _isGameEnded;

    public BoardPresenter(
        BoardConfig boardConfig,
        GameRulesConfig gameRulesConfig,
        FruitConfig fruitConfig,
        Transform fruitParent,
        Func<FruitType> getRandomType = null)
    {
        _boardConfig = boardConfig;
        _gameRulesConfig = gameRulesConfig;
        _model = new BoardModel(
            boardConfig.Width,
            boardConfig.Height,
            gameRulesConfig != null ? gameRulesConfig.MinMatchCount : 3);
        _pool = new FruitPool(fruitConfig, fruitParent, boardConfig.PoolInitialCountPerType);
        _fruitParent = fruitParent;
        _getRandomType = getRandomType ?? (() => fruitConfig?.GetRandomFruitData()?.Type ?? FruitType.Apple);
    }

    public void Initialize(MonoBehaviour coroutineRunner)
    {
        _viewGrid = new GameObject[_boardConfig.Width, _boardConfig.Height];
        _model.Initialize(_getRandomType);

        for (int y = 0; y < _boardConfig.Height; y++)
        {
            for (int x = 0; x < _boardConfig.Width; x++)
            {
                Vector2 worldPos = new Vector2(x - _boardConfig.SpacingX, y - _boardConfig.SpacingY);
                var type = _model.GetCell(x, y);
                if (!type.HasValue) continue;

                GameObject go = _pool.GetByType(type.Value, worldPos);
                if (go == null) go = _pool.GetRandom(worldPos);
                if (go == null) continue;

                go.transform.SetParent(_fruitParent);
                var fruit = go.GetComponent<Fruit>();
                if (fruit != null)
                {
                    fruit.SetIndicies(x, y);
                    fruit.type = type.Value;
                }
                _viewGrid[x, y] = go;
            }
        }

        GameEvents.RaiseBoardInitialized();
    }

    public void OnGameEnded()
    {
        _isGameEnded = true;
    }

    public void SelectFruit(Fruit fruit, MonoBehaviour coroutineRunner)
    {
        if (_isGameEnded || _isProcessingMove) return;
        if (fruit == null) return;

        if (_selectedFruit == null)
        {
            _selectedFruit = fruit;
            return;
        }

        if (_selectedFruit == fruit)
        {
            _selectedFruit = null;
            return;
        }

        int x1 = _selectedFruit.xIndex, y1 = _selectedFruit.yIndex;
        int x2 = fruit.xIndex, y2 = fruit.yIndex;
        _selectedFruit = null;

        if (!_model.TrySwap(x1, y1, x2, y2))
            return;

        SwapViewCells(x1, y1, x2, y2);
        GameEvents.RaiseSwapCompleted(new Vector2Int(x1, y1), new Vector2Int(x2, y2));

        _isProcessingMove = true;
        coroutineRunner.StartCoroutine(ProcessMatchesAfterSwap(x1, y1, x2, y2, coroutineRunner));
    }

    private void SwapViewCells(int x1, int y1, int x2, int y2)
    {
        GameObject a = _viewGrid[x1, y1];
        GameObject b = _viewGrid[x2, y2];
        _viewGrid[x1, y1] = b;
        _viewGrid[x2, y2] = a;

        if (a != null)
        {
            var fa = a.GetComponent<Fruit>();
            if (fa != null)
            {
                fa.SetIndicies(x2, y2);
                fa.MoveToTarget(new Vector2(x2 - _boardConfig.SpacingX, y2 - _boardConfig.SpacingY), _boardConfig.FallDuration);
            }
        }
        if (b != null)
        {
            var fb = b.GetComponent<Fruit>();
            if (fb != null)
            {
                fb.SetIndicies(x1, y1);
                fb.MoveToTarget(new Vector2(x1 - _boardConfig.SpacingX, y1 - _boardConfig.SpacingY), _boardConfig.FallDuration);
            }
        }
    }

    private IEnumerator ProcessMatchesAfterSwap(int x1, int y1, int x2, int y2, MonoBehaviour coroutineRunner)
    {
        yield return new WaitForSeconds(0.2f);

        List<Vector2Int> toRemove = _model.GetMatchedCells();

        if (toRemove.Count == 0)
        {
            _model.TrySwap(x1, y1, x2, y2);
            SwapViewCells(x1, y1, x2, y2);
            GameEvents.RaiseSwapReverted(new Vector2Int(x1, y1), new Vector2Int(x2, y2));
            _isProcessingMove = false;
            yield break;
        }

        yield return new WaitForSeconds(_boardConfig.PauseBeforeFall);

        while (toRemove.Count > 0)
        {
            GameEvents.RaiseMatchesFound(toRemove);
            foreach (var c in toRemove)
            {
                GameObject go = _viewGrid[c.x, c.y];
                if (go != null)
                {
                    var f = go.GetComponent<Fruit>();
                    if (f != null) f.PlayDestroyEffect();
                    _pool.Return(go);
                }
                _viewGrid[c.x, c.y] = null;
            }

            GameEvents.RaiseFruitsDestroyed(toRemove.Count);
            _model.RemoveCells(toRemove);

            yield return new WaitForSeconds(_boardConfig.DelayBeforeNewFruitsFall);

            var gravityMoves = _model.ApplyGravity();
            foreach (var (from, to) in gravityMoves)
            {
                GameObject go = _viewGrid[from.x, from.y];
                _viewGrid[from.x, from.y] = null;
                _viewGrid[to.x, to.y] = go;
                if (go != null)
                {
                    var f = go.GetComponent<Fruit>();
                    if (f != null)
                    {
                        f.SetIndicies(to.x, to.y);
                        f.MoveToTarget(new Vector2(to.x - _boardConfig.SpacingX, to.y - _boardConfig.SpacingY), _boardConfig.FallDuration);
                    }
                }
            }

            var spawns = _model.SpawnNewFruits(_getRandomType);
            float topY = (_boardConfig.Height - 1) - _boardConfig.SpacingY;
            float spawnY = topY + _boardConfig.SpawnRowsAbove;

            foreach (var (pos, type) in spawns)
            {
                Vector2 spawnPos = new Vector2(pos.x - _boardConfig.SpacingX, spawnY);
                GameObject go = _pool.GetByType(type, spawnPos);
                if (go == null) continue;
                go.transform.SetParent(_fruitParent);
                var f = go.GetComponent<Fruit>();
                if (f != null)
                {
                    f.SetIndicies(pos.x, pos.y);
                    f.type = type;
                    f.MoveToTarget(new Vector2(pos.x - _boardConfig.SpacingX, pos.y - _boardConfig.SpacingY), _boardConfig.FallDuration);
                }
                _viewGrid[pos.x, pos.y] = go;
            }

            yield return new WaitForSeconds(_boardConfig.FallDuration + 0.1f);
            toRemove = _model.GetMatchedCells();
        }

        _isProcessingMove = false;
    }

    public void ReturnAllToPool()
    {
        if (_viewGrid == null) return;
        for (int x = 0; x < _boardConfig.Width; x++)
        {
            for (int y = 0; y < _boardConfig.Height; y++)
            {
                if (_viewGrid[x, y] != null)
                {
                    _pool.Return(_viewGrid[x, y]);
                    _viewGrid[x, y] = null;
                }
            }
        }
    }
}
