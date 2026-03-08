using System.Collections;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    [SerializeField] [Tooltip("Опционально: дочерний ParticleSystem для эффекта уничтожения. Если не задан — ищется среди дочерних объектов.")]
    private ParticleSystem _destroyEffect;

    public FruitType type;

    public int xIndex;
    public int yIndex;

    public bool isMatched;
    public bool isMoving;

    private ParticleSystem DestroyEffect => _destroyEffect != null ? _destroyEffect : GetComponentInChildren<ParticleSystem>(true);

    public enum FruitType
    {
        Apple,
        Banana,
        Grape,
        Pear
    }

    public void SetIndicies(int _x, int _y)
    {
        xIndex = _x;
        yIndex = _y;
    }

    public void MoveToTarget(Vector2 targetPos, float duration = 0.2f)
    {
        StartCoroutine(MoveCor(targetPos, duration));
    }

    private IEnumerator MoveCor(Vector2 targetPos, float duration)
    {
        isMoving = true;

        Vector2 startPos = transform.position;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            transform.position = Vector2.Lerp(startPos, targetPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPos;
        isMoving = false;
    }

    /// <summary>
    /// Проигрывает эффект уничтожения (дочерний ParticleSystem) в позиции фрукта.
    /// Создаёт копию эффекта в мире, чтобы объект можно было сразу вернуть в пул.
    /// </summary>
    public void PlayDestroyEffect()
    {
        ParticleSystem ps = DestroyEffect;
        if (ps == null)
            return;

        GameObject effectInstance = Instantiate(ps.gameObject, transform.position, transform.rotation);
        ParticleSystem instancePs = effectInstance.GetComponent<ParticleSystem>();
        if (instancePs != null)
        {
            instancePs.Clear(true);
            instancePs.Play(true);
            var main = instancePs.main;
            float lifetime = main.startLifetime.constant;
            if (main.startLifetime.mode == ParticleSystemCurveMode.TwoConstants)
                lifetime = main.startLifetime.constantMax;
            float duration = main.duration + lifetime;
            Destroy(effectInstance, Mathf.Max(1f, duration));
        }
        else
        {
            Destroy(effectInstance, 1f);
        }
    }
}
