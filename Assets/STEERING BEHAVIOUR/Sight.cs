using System.Collections.Generic;
using UnityEngine;

public class Sight : MonoBehaviour
{
    public float radius = 10f;
    public List<IVisible> objectsOnSight = new List<IVisible>();

    private IVisible selfVisible;

    private void Awake()
    {
        selfVisible = GetComponent<IVisible>();
    }

    private void Update()
    {
        objectsOnSight.Clear();
        Collider[] potentialVisibles = Physics.OverlapSphere(transform.position, radius);
        foreach (var c in potentialVisibles)
        {
            IVisible visible = c.GetComponentInParent<IVisible>();
            if (visible != null && visible.GetTransform() != transform && !objectsOnSight.Contains(visible))
            {
                objectsOnSight.Add(visible);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (selfVisible == null)
        {
            selfVisible = GetComponent<IVisible>();
        }

        Color c = new Color(1f, 1f, 1f, 0.35f);
        if (selfVisible != null)
        {
            if (selfVisible.IsCivilian()) c = new Color(0.45f, 1f, 0.35f, 0.35f);
            else if (selfVisible.IsCriminal()) c = new Color(1f, 0.3f, 0.2f, 0.35f);
            else if (selfVisible.IsPolice()) c = new Color(0.35f, 0.45f, 1f, 0.35f);
        }

        SteeringGizmos.DrawCircleXZ(new Vector3(transform.position.x, 0.05f, transform.position.z), radius, c);
    }
}
