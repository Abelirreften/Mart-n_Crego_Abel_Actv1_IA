using UnityEngine;

public class PursuitBehaviour : BaseBehaviour
{
    public float pursuitDistance = 12f;
    public float maxPredictionTime = 0.8f;

    public bool pursuePolice = false;
    public bool pursueCivilians = false;
    public bool pursueCriminals = false;

    public Transform CurrentTarget { get; private set; }
    public Vector3 LastPredictedPosition { get; private set; }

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
        CurrentTarget = null;

        IVisible target = FindClosestVisible(pursuitDistance, pursueCivilians, pursueCriminals, pursuePolice, out float dist);
        if (target == null)
        {
            return;
        }

        CurrentTarget = target.GetTransform();
        float mySpeed = ownSteering != null ? ownSteering.maxSpeed : 4f;
        float predictionTime = Mathf.Clamp(dist / Mathf.Max(mySpeed, 0.1f), 0f, maxPredictionTime);

        Vector3 targetVel = target.GetVelocity();
        targetVel.y = 0f;

        Vector3 predictedPos = CurrentTarget.position + targetVel * predictionTime;
        predictedPos.y = transform.position.y;
        LastPredictedPosition = predictedPos;

        Vector3 toPredicted = predictedPos - transform.position;
        toPredicted.y = 0f;

        if (toPredicted.sqrMagnitude > 0.0001f)
        {
            desiredDirection = toPredicted.normalized;
            normalizedWeight = 1f;
        }
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || CurrentTarget == null)
        {
            return;
        }

        Gizmos.color = new Color(1f, 0.25f, 0.25f, 0.85f);
        Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, LastPredictedPosition + Vector3.up * 0.5f);
        Gizmos.DrawWireSphere(LastPredictedPosition + Vector3.up * 0.5f, 0.3f);
    }
}
