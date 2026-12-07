using UnityEngine;

public class SeekBehaviour : BaseBehaviour
{
    public float seekDistance = 10f;
    public bool seekPolice = false;
    public bool seekCivilians = false;
    public bool seekCriminals = false;

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;

        IVisible target = FindClosestVisible(seekDistance, seekCivilians, seekCriminals, seekPolice, out float dist);
        if (target != null && dist > 0.0001f)
        {
            Vector3 toTarget = target.GetTransform().position - transform.position;
            toTarget.y = 0f;
            desiredDirection = toTarget.normalized;
            normalizedWeight = 1f;
        }

        Debug.DrawRay(transform.position + Vector3.up, desiredDirection, Color.yellow, 0.1f);
    }
}
