using UnityEngine;

public class ObstacleAvoidanceBehaviour : BaseBehaviour
{
    [Header("Rayos Frontales (Whiskers)")]
    public float lookAheadDistance = 3.2f;
    public float whiskerAngle = 38f;
    public float rayOriginHeight = 0.5f;

    [Header("Rodeo y Margen de Seguridad")]
    [Range(0f, 2f)]
    public float tangentialSlideStrength = 1.2f;
    public float personalRadius = 1.4f;

    public LayerMask obstacleLayer = ~0;

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;

        Vector3 origin = transform.position + Vector3.up * rayOriginHeight;
        Vector3 forward = GetFlatForward();

        Vector3[] directions =
        {
            forward,
            Quaternion.Euler(0f, -whiskerAngle, 0f) * forward,
            Quaternion.Euler(0f, whiskerAngle, 0f) * forward
        };
        float[] rayScale = { 1f, 0.85f, 0.85f };

        for (int i = 0; i < directions.Length; i++)
        {
            float maxDist = lookAheadDistance * rayScale[i];
            if (TryGetClosestObstacleHit(origin, directions[i], maxDist, out RaycastHit hit))
            {
                Vector3 normal = hit.normal;
                normal.y = 0f;
                normal = normal.sqrMagnitude > 0.0001f ? normal.normalized : -directions[i];

                float proximity = Mathf.InverseLerp(maxDist, 0f, hit.distance);
                AddAvoidanceForce(normal, proximity, tangentialSlideStrength, forward, ref desiredDirection, ref normalizedWeight);
            }
        }

        Collider[] nearby = Physics.OverlapSphere(origin, personalRadius, obstacleLayer, QueryTriggerInteraction.Ignore);
        foreach (var col in nearby)
        {
            if (IsIgnoredCollider(col))
            {
                continue;
            }

            Vector3 away = origin - col.ClosestPoint(origin);
            away.y = 0f;
            float dist = away.magnitude;

            if (dist > 0.0001f && dist < personalRadius)
            {
                float weight = Mathf.InverseLerp(personalRadius, 0f, dist);
                AddAvoidanceForce(away.normalized, weight, tangentialSlideStrength * 0.6f, forward, ref desiredDirection, ref normalizedWeight);
            }
        }

        if (desiredDirection.sqrMagnitude > 0.0001f)
        {
            desiredDirection.Normalize();
        }
    }

    private void AddAvoidanceForce(Vector3 normal, float weight, float slideStrength, Vector3 forward, ref Vector3 desiredDirection, ref float normalizedWeight)
    {
        Vector3 tangent = Vector3.Cross(normal, Vector3.up).normalized;
        float sideSign = Vector3.Dot(forward, tangent) >= 0f ? 1f : -1f;
        desiredDirection += (normal + tangent * (sideSign * slideStrength)).normalized * weight;
        normalizedWeight = Mathf.Max(normalizedWeight, weight);
    }

    private Vector3 GetFlatForward()
    {
        Vector3 forward = transform.forward;
        forward.y = 0f;
        return forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
    }

    private bool TryGetClosestObstacleHit(Vector3 origin, Vector3 direction, float maxDistance, out RaycastHit closestHit)
    {
        RaycastHit[] hits = Physics.RaycastAll(origin, direction, maxDistance, obstacleLayer, QueryTriggerInteraction.Ignore);
        closestHit = default;
        float closestDist = float.MaxValue;
        bool found = false;

        foreach (var hit in hits)
        {
            if (!IsIgnoredCollider(hit.collider) && hit.distance < closestDist)
            {
                closestDist = hit.distance;
                closestHit = hit;
                found = true;
            }
        }

        return found;
    }

    private bool IsIgnoredCollider(Collider col)
    {
        if (col == null || col.transform.IsChildOf(transform) || transform.IsChildOf(col.transform))
        {
            return true;
        }
        if (col.GetComponentInParent<IVisible>() != null)
        {
            return true;
        }
        return col.gameObject.CompareTag("Ground") || col.gameObject.name.Contains("Floor") || col.gameObject.name.Contains("Ground");
    }

    private void OnDrawGizmos()
    {
        Vector3 origin = transform.position + Vector3.up * rayOriginHeight;
        Vector3 forward = GetFlatForward();

        Gizmos.color = new Color(1f, 0.45f, 0f, 0.45f);
        Gizmos.DrawLine(origin, origin + forward * lookAheadDistance);
        Gizmos.DrawLine(origin, origin + (Quaternion.Euler(0f, -whiskerAngle, 0f) * forward) * (lookAheadDistance * 0.85f));
        Gizmos.DrawLine(origin, origin + (Quaternion.Euler(0f, whiskerAngle, 0f) * forward) * (lookAheadDistance * 0.85f));
    }
}
