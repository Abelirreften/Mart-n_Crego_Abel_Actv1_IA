using UnityEngine;

public static class SteeringGizmos
{
    public static void DrawCircleXZ(Vector3 center, float radius, Color color, int segments = 32)
    {
        if (radius <= 0.001f || segments < 3)
        {
            return;
        }

        Gizmos.color = color;
        float step = Mathf.PI * 2f / segments;
        Vector3 prev = center + new Vector3(Mathf.Cos(0f) * radius, 0f, Mathf.Sin(0f) * radius);

        for (int i = 1; i <= segments; i++)
        {
            float angle = step * i;
            Vector3 next = center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}
