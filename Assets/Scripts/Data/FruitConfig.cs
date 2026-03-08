using UnityEngine;

/// <summary>
/// Конфигурация всех типов фруктов. Создаётся через Create → Match3 → Fruit Config.
/// Содержит массив FruitData; на доске спавнится случайный фрукт из этого списка.
/// </summary>
[CreateAssetMenu(fileName = "FruitConfig", menuName = "Match3/Fruit Config")]
public class FruitConfig : ScriptableObject
{
    [SerializeField] private FruitData[] _fruits;

    /// <summary>
    /// Возвращает случайный префаб фрукта из конфигурации.
    /// </summary>
    public GameObject GetRandomPrefab()
    {
        if (_fruits == null || _fruits.Length == 0)
            return null;

        int index = Random.Range(0, _fruits.Length);
        return _fruits[index].Prefab;
    }

    /// <summary>
    /// Возвращает случайный FruitData (для расширения: очки, спрайт и т.д.).
    /// </summary>
    public FruitData GetRandomFruitData()
    {
        if (_fruits == null || _fruits.Length == 0)
            return null;

        int index = Random.Range(0, _fruits.Length);
        return _fruits[index];
    }

    public int Count => _fruits != null ? _fruits.Length : 0;

    /// <summary>
    /// Все типы фруктов для инициализации пула.
    /// </summary>
    public FruitData[] Fruits => _fruits;

    /// <summary>
    /// Префаб по типу фрукта (для пула).
    /// </summary>
    public GameObject GetPrefabByType(Fruit.FruitType type)
    {
        if (_fruits == null) return null;
        foreach (FruitData data in _fruits)
        {
            if (data != null && data.Type == type)
                return data.Prefab;
        }
        return null;
    }
}
