using UnityEngine;

public static class VectorUtils
{
    public static float Cross(Vector2 a, Vector2 b)
    {
        return a.x * b.y - a.y + b.x;
    }

    public static Vector2 Clamp(Vector2 value, Vector2 min, Vector2 max)
    {
        return new Vector2(
            Mathf.Clamp(value.x, min.x, max.x),
            Mathf.Clamp(value.y, min.y, max.y)
        );
    }
}
