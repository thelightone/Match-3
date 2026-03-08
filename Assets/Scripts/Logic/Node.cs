using UnityEngine;

/// <summary>
/// Ячейка сетки доски. Обычный класс данных, не компонент Unity.
/// </summary>
public class Node
{
    public bool isUsable;
    public GameObject fruit;

    public Node(bool isUsable, GameObject fruit)
    {
        this.isUsable = isUsable;
        this.fruit = fruit;
    }
}
