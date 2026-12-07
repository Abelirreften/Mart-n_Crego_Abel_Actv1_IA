using UnityEngine;

/// <summary>
/// Combina todos los BaseBehaviour hijos, calcula la velocidad suavizada
/// y evita que el agente atraviese paredes u obstáculos móviles.
/// </summary>
public class SteeringMachine : MonoBehaviour
{
    [Header("Movimiento")]
    public float maxSpeed = 4.5f;
    public float steeringSmoothness = 10f;
    public float agentRadius = 0.5f;

    public Vector3 Velocity { get; private set; }
    public bool IsStopped { get; set; }

    private BaseBehaviour[] behaviours;
    private Collider ownCollider;

    private void Awake()
    {
        RefreshBehaviours();
        ownCollider = GetComponent<Collider>();
    }

    public void RefreshBehaviours()
    {
        behaviours = GetComponentsInChildren<BaseBehaviour>();
    }

    private void Update()
    {
        if (IsStopped)
        {
            Velocity = Vector3.zero;
            return;
        }

        // 1. Sumar la dirección deseada de cada comportamiento multiplicada por su peso
        Vector3 steeringSum = Vector3.zero;
        foreach (var b in behaviours)
        {
            if (b == null || !b.enabled)
            {
                continue;
            }

            b.Execute(out Vector3 dir, out float weight);
            steeringSum += dir * (weight * b.weightMultiplier);
        }

        steeringSum.y = 0f;

        // 2. Limitar la magnitud a 1 (permite frenar en Arrive cuando el peso es < 1)
        Vector3 desiredVelocity = Vector3.ClampMagnitude(steeringSum, 1f) * maxSpeed;

        // 3. Suavizar el cambio de velocidad para evitar giros bruscos o temblores
        Velocity = Vector3.Lerp(Velocity, desiredVelocity, steeringSmoothness * Time.deltaTime);
        Velocity = new Vector3(Velocity.x, 0f, Velocity.z);

        // 4. Mover y rotar suavemente hacia la dirección de avance
        if (Velocity.sqrMagnitude > 0.0001f)
        {
            transform.position += Velocity * Time.deltaTime;
            transform.forward = Vector3.Slerp(transform.forward, Velocity.normalized, steeringSmoothness * Time.deltaTime);
        }

        // 5. Resolución física simple: impide atravesar paredes u obstáculos móviles
        ResolveObstacleCollisions();
    }

    private void ResolveObstacleCollisions()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, agentRadius, ~0, QueryTriggerInteraction.Ignore);
        foreach (var col in hits)
        {
            if (col == ownCollider || col.transform.IsChildOf(transform))
            {
                continue;
            }
            if (col.GetComponentInParent<IVisible>() != null)
            {
                continue;
            }
            if (col.gameObject.name.Contains("Floor") || col.gameObject.name.Contains("Ground"))
            {
                continue;
            }

            if (ownCollider != null && Physics.ComputePenetration(
                ownCollider, transform.position, transform.rotation,
                col, col.transform.position, col.transform.rotation,
                out Vector3 pushDir, out float pushDist))
            {
                pushDir.y = 0f;
                if (pushDir.sqrMagnitude > 0.0001f)
                {
                    transform.position += pushDir.normalized * pushDist;
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || Velocity.sqrMagnitude < 0.01f)
        {
            return;
        }

        Gizmos.color = Color.green;
        Vector3 start = transform.position + Vector3.up * 0.6f;
        Gizmos.DrawLine(start, start + Velocity.normalized * 1.5f);
    }
}
