using UnityEngine;

namespace KnghtAdventure.Utils
{
    public static class Utils
    {
        // Возвращает случайное направление по плоскости XZ (нормализованное)
        public static Vector3 GetRandomDir()
        {
            Vector2 circle = Random.insideUnitCircle.normalized;
            return new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        }
    }
}
