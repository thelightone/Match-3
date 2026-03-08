using UnityEngine;

/// <summary>
/// Данные одного типа фрукта. Создаётся как asset через Create → Match3 → Fruit Data.
/// </summary>
[CreateAssetMenu(fileName = "FruitData", menuName = "Match3/Fruit Data")]
public class FruitData : ScriptableObject
{
    [SerializeField] private Fruit.FruitType _type;
    [SerializeField] private GameObject _prefab;

    public Fruit.FruitType Type => _type;
    public GameObject Prefab => _prefab;
}
