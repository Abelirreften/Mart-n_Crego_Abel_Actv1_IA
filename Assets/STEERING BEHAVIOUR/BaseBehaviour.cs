using UnityEngine;

public abstract class BaseBehaviour : MonoBehaviour
{
    public float weightMultiplier = 1f;

    protected Sight sight;

    protected virtual void Awake()
    {
        sight = GetComponentInParent<Sight>();
    }

    public abstract void Execute(out Vector3 desiredDirection, out float normalizedWeight);

    protected static bool MatchesRole(IVisible visible, bool civ, bool crim, bool pol)
    {
        return (visible.IsCivilian() && civ) ||
               (visible.IsCriminal() && crim) ||
               (visible.IsPolice() && pol);
    }

    protected IVisible FindClosestVisible(float maxDist, bool civ, bool crim, bool pol, out float closestDist)
    {
        closestDist = float.MaxValue;
        if (sight == null)
        {
            return null;
        }

        IVisible closest = null;
        foreach (IVisible visible in sight.objectsOnSight)
        {
            if (!MatchesRole(visible, civ, crim, pol))
            {
                continue;
            }

            Vector3 diff = visible.GetTransform().position - transform.position;
            diff.y = 0f;
            float d = diff.magnitude;

            if (d <= maxDist && d < closestDist)
            {
                closestDist = d;
                closest = visible;
            }
        }

        return closest;
    }
}
