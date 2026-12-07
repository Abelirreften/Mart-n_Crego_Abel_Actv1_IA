using UnityEngine;

public class Civilian : MonoBehaviour, IVisible
{
    public float evacuateDistance = 1.1f;

    private SteeringMachine steeringMachine;
    private ArriveBehaviour arriveBehaviour;

    private void Awake()
    {
        steeringMachine = GetComponent<SteeringMachine>();
        arriveBehaviour = GetComponent<ArriveBehaviour>();
    }

    private void Update()
    {
        if (arriveBehaviour != null && arriveBehaviour.target != null)
        {
            Vector3 diff = arriveBehaviour.target.position - transform.position;
            diff.y = 0f;
            if (diff.magnitude <= evacuateDistance)
            {
                Evacuate();
            }
        }
    }

    public bool IsCivilian() => true;
    public bool IsCriminal() => false;
    public bool IsPolice() => false;
    public Transform GetTransform() => transform;
    public Vector3 GetVelocity() => steeringMachine != null ? steeringMachine.Velocity : Vector3.zero;

    public void Evacuate() => Deactivate(escaped: true);
    public void Capture() => Deactivate(escaped: false);

    private void Deactivate(bool escaped)
    {
        if (!gameObject.activeInHierarchy)
        {
            return;
        }

        if (steeringMachine != null)
        {
            steeringMachine.IsStopped = true;
        }
        gameObject.SetActive(false);

        if (escaped)
        {
            SimulationManager.Instance?.NotifyCivilianEscaped();
        }
        else
        {
            SimulationManager.Instance?.NotifyCivilianCaptured();
        }
    }
}
