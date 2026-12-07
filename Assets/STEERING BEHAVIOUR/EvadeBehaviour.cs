using UnityEngine;

public class EvadeBehaviour : BaseBehaviour
{
    public float evasionDistance = 5f;
    public bool usePrediction = false;
    public float maxPredictionTime = 0.7f;

    public bool evadePolice = false;
    public bool evadeCivilians = false;
    public bool evadeCriminals = false;

    private SteeringMachine ownSteering;

    protected override void Awake()
    {
        base.Awake();
        ownSteering = GetComponentInParent<SteeringMachine>();
    }

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;

        if (sight == null)
        {
            return;
        }

        float mySpeed = ownSteering != null ? ownSteering.maxSpeed : 4f;

        foreach (IVisible visible in sight.objectsOnSight)
        {
            if (!MatchesRole(visible, evadeCivilians, evadeCriminals, evadePolice))
            {
                continue;
            }

            Vector3 threatPos = visible.GetTransform().position;
            Vector3 toThreat = threatPos - transform.position;
            toThreat.y = 0f;
            float distance = toThreat.magnitude;

            if (distance > evasionDistance || distance <= 0.0001f)
            {
                continue;
            }

            Vector3 fleeFrom = threatPos;
            if (usePrediction)
            {
                float t = Mathf.Clamp(distance / Mathf.Max(mySpeed, 0.1f), 0f, maxPredictionTime);
                Vector3 vel = visible.GetVelocity();
                vel.y = 0f;
                fleeFrom += vel * t;
            }

            Vector3 away = transform.position - fleeFrom;
            away.y = 0f;
            if (away.sqrMagnitude < 0.0001f)
            {
                away = -toThreat;
            }

            float weight = Mathf.InverseLerp(evasionDistance, 0f, distance);
            desiredDirection += away.normalized * weight;
            normalizedWeight = Mathf.Max(normalizedWeight, weight);
        }

        if (desiredDirection.sqrMagnitude > 0.0001f)
        {
            desiredDirection.Normalize();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Color c = usePrediction ? new Color(1f, 0.8f, 0.2f, 0.45f) : new Color(0.2f, 0.9f, 1f, 0.35f);
        SteeringGizmos.DrawCircleXZ(new Vector3(transform.position.x, 0.06f, transform.position.z), evasionDistance, c);
    }
}
