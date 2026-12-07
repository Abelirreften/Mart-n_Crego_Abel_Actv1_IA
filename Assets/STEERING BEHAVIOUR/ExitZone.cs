using UnityEngine;

public class ExitZone : MonoBehaviour
{
    private BoxCollider boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    private void Update()
    {
        if (boxCollider == null)
        {
            return;
        }

        Vector3 center = transform.TransformPoint(boxCollider.center);
        Vector3 halfExtents = Vector3.Scale(boxCollider.size * 0.5f, transform.lossyScale);

        foreach (Collider col in Physics.OverlapBox(center, halfExtents, transform.rotation))
        {
            Civilian civilian = col.GetComponentInParent<Civilian>();
            if (civilian != null && civilian.gameObject.activeInHierarchy)
            {
                civilian.Evacuate();
            }
        }
    }
}
