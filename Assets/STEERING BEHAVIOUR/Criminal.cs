using UnityEngine;

public class Criminal : MonoBehaviour, IVisible
{
    public float captureRadius = 1.15f;

    private SteeringMachine steeringMachine;
    private Sight sight;

    private void Awake()
    {
        steeringMachine = GetComponent<SteeringMachine>();
        sight = GetComponent<Sight>();
    }

    private void Update()
    {
        if (sight == null || !gameObject.activeInHierarchy)
        {
            return;
        }

        foreach (IVisible visible in sight.objectsOnSight)
        {
            if (!visible.IsCivilian())
            {
                continue;
            }

            Vector3 diff = visible.GetTransform().position - transform.position;
            diff.y = 0f;
            if (diff.magnitude <= captureRadius)
            {
                Civilian civilian = visible.GetTransform().GetComponent<Civilian>();
                if (civilian != null)
                {
                    civilian.Capture();
                    break;
                }
            }
        }
    }

    public bool IsCivilian() => false;
    public bool IsCriminal() => true;
    public bool IsPolice() => false;
    public Transform GetTransform() => transform;
    public Vector3 GetVelocity() => steeringMachine != null ? steeringMachine.Velocity : Vector3.zero;

    public void Arrest()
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
        SimulationManager.Instance?.NotifyCriminalArrested();
    }
}
