using UnityEngine;

public class Police : MonoBehaviour, IVisible
{
    public float arrestRadius = 1.25f;
    public float arriveActivationDistance = 4f;

    private SteeringMachine steeringMachine;
    private Sight sight;
    private ArriveBehaviour arriveBehaviour;

    private void Awake()
    {
        steeringMachine = GetComponent<SteeringMachine>();
        sight = GetComponent<Sight>();
        arriveBehaviour = GetComponent<ArriveBehaviour>();
    }

    private void Update()
    {
        if (sight == null || !gameObject.activeInHierarchy)
        {
            return;
        }

        Transform closestCriminal = null;
        float closestDist = float.MaxValue;

        foreach (IVisible visible in sight.objectsOnSight)
        {
            if (!visible.IsCriminal())
            {
                continue;
            }

            Vector3 diff = visible.GetTransform().position - transform.position;
            diff.y = 0f;
            float dist = diff.magnitude;

            if (dist < closestDist)
            {
                closestDist = dist;
                closestCriminal = visible.GetTransform();
            }
        }

        if (arriveBehaviour != null)
        {
            arriveBehaviour.SetTarget(closestCriminal != null && closestDist <= arriveActivationDistance ? closestCriminal : null);
        }

        if (closestCriminal != null && closestDist <= arrestRadius)
        {
            Criminal criminal = closestCriminal.GetComponent<Criminal>();
            if (criminal != null)
            {
                criminal.Arrest();
            }
        }
    }

    public bool IsCivilian() => false;
    public bool IsCriminal() => false;
    public bool IsPolice() => true;
    public Transform GetTransform() => transform;
    public Vector3 GetVelocity() => steeringMachine != null ? steeringMachine.Velocity : Vector3.zero;
}
