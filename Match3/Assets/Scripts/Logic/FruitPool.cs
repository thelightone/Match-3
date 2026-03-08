using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Пул объектов для фруктов. Выдаёт и принимает обратно экземпляры по типу фрукта,
/// переключая их через SetActive вместо Instantiate/Destroy.
/// </summary>
public class FruitPool
{
    private readonly Dictionary<Fruit.FruitType, Queue<GameObject>> _pools = new Dictionary<Fruit.FruitType, Queue<GameObject>>();
    private readonly FruitConfig _config;
    private readonly Transform _parent;

    public FruitPool(FruitConfig config, Transform parent, int initialCountPerType = 3)
    {
        _config = config;
        _parent = parent;

        if (_config == null || _config.Fruits == null)
            return;

        foreach (FruitData data in _config.Fruits)
        {
            if (data == null || data.Prefab == null)
                continue;

            var queue = new Queue<GameObject>();
            _pools[data.Type] = queue;

            for (int i = 0; i < initialCountPerType; i++)
            {
                GameObject instance = Object.Instantiate(data.Prefab, _parent);
                instance.SetActive(false);
                queue.Enqueue(instance);
            }
        }
    }

    /// <summary>
    /// Получить случайный фрукт из пула (включает объект и возвращает).
    /// </summary>
    public GameObject GetRandom(Vector2 position)
    {
        FruitData data = _config.GetRandomFruitData();
        if (data == null)
            return null;

        GameObject instance = GetByType(data.Type);
        if (instance == null)
            return null;

        instance.transform.position = position;
        instance.SetActive(true);
        return instance;
    }

    /// <summary>
    /// Получить фрукт заданного типа (для data-driven спавна по типу из модели).
    /// </summary>
    public GameObject GetByType(Fruit.FruitType type, Vector2 position)
    {
        GameObject instance = GetByType(type);
        if (instance == null)
            return null;
        instance.transform.position = position;
        instance.SetActive(true);
        return instance;
    }

    /// <summary>
    /// Вернуть фрукт в пул (выключает объект).
    /// </summary>
    public void Return(GameObject fruitGo)
    {
        if (fruitGo == null)
            return;

        Fruit fruit = fruitGo.GetComponent<Fruit>();
        if (fruit == null || !_pools.ContainsKey(fruit.type))
            return;

        fruitGo.SetActive(false);
        fruitGo.transform.SetParent(_parent);
        _pools[fruit.type].Enqueue(fruitGo);
    }

    /// <summary>
    /// Вернуть все переданные объекты в пул.
    /// </summary>
    public void ReturnAll(IEnumerable<GameObject> objects)
    {
        if (objects == null)
            return;
        foreach (GameObject go in objects)
            Return(go);
    }

    /// <summary>Внутренний метод: получить или создать экземпляр заданного типа (без позиции и SetActive).</summary>
    internal GameObject GetByType(Fruit.FruitType type)
    {
        if (!_pools.TryGetValue(type, out Queue<GameObject> queue))
            return null;

        if (queue.Count > 0)
            return queue.Dequeue();

        GameObject prefab = _config.GetPrefabByType(type);
        if (prefab == null)
            return null;

        GameObject instance = Object.Instantiate(prefab, _parent);
        return instance;
    }
}
