using UnityEngine;

public class ArriveBehaviour : BaseBehaviour
{
    public Transform target;
    public float slowingRadius = 4f;
    public float stopRadius = 0.75f;

    public bool HasArrived { get; private set; }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;
        HasArrived = false;

        if (target == null)
        {
            return;
        }

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        float distance = toTarget.magnitude;

        if (distance <= stopRadius)
        {
            HasArrived = true;
            return;
        }

        desiredDirection = toTarget.normalized;
        normalizedWeight = Mathf.Clamp01(distance / Mathf.Max(slowingRadius, 0.01f));

        Debug.DrawRay(transform.position + Vector3.up, desiredDirection * normalizedWeight, Color.white, 0.1f);
    }

    private void OnDrawGizmosSelected()
    {
        if (target == null)
        {
            return;
        }

        Gizmos.color = new Color(1f, 1f, 1f, 0.35f);
        Gizmos.DrawWireSphere(target.position, slowingRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(target.position, stopRadius);
    }
}
